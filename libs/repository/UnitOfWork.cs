using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

public interface IUnitOfWork<TTenantId> : IDisposable
where TTenantId : notnull
{
    Task Commit(CancellationToken cancellationToken);
}

public interface IUnitOfWork<TSelf, TTenantId> : IUnitOfWork<TTenantId>
where TSelf : IUnitOfWork<TSelf, TTenantId>
where TTenantId : notnull
{
    static abstract TSelf Open(TTenantId tenant);
}

public interface IEntityStore
{
    TEntity? Find<TEntityId, TEntity>(TEntityId id)
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    IReadOnlyList<TEntity> All<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    void Track<TEntityId, TEntity>(TEntity entity)
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;
}

public sealed class InMemoryUoW<TTenantId> : IUnitOfWork<InMemoryUoW<TTenantId>, TTenantId>, IEntityStore
where TTenantId : notnull
{
    static readonly InMemoryDatabase SharedDatabase = new();

    readonly InMemoryDatabase database;
    readonly TTenantId tenant;
    readonly Dictionary<Partition, object> addedEntities = new();
    readonly List<Action> merges = new();

    public InMemoryUoW(InMemoryDatabase database, TTenantId tenant)
    {
        this.database = database;
        this.tenant = tenant;
    }

    public static InMemoryUoW<TTenantId> Open(TTenantId tenant)
    {
        return new InMemoryUoW<TTenantId>(SharedDatabase, tenant);
    }

    TEntity? IEntityStore.Find<TEntityId, TEntity>(TEntityId id)
    where TEntity : class
    {
        if (Added<TEntityId, TEntity>().TryGetValue(id, out var added)) return added;

        var committed = database.Read<TEntityId, TEntity>(PartitionFor<TEntity>());
        return committed.TryGetValue(id, out var stored) ? stored : null;
    }

    IReadOnlyList<TEntity> IEntityStore.All<TEntityId, TEntity>()
    where TEntity : class
    {
        var entities = database.Read<TEntityId, TEntity>(PartitionFor<TEntity>());
        foreach (var (id, added) in Added<TEntityId, TEntity>()) entities[id] = added;

        return entities.Values.ToList();
    }

    void IEntityStore.Track<TEntityId, TEntity>(TEntity entity)
    where TEntity : class
    {
        Added<TEntityId, TEntity>().Add(entity.Id, entity);
    }

    Dictionary<TEntityId, TEntity> Added<TEntityId, TEntity>()
    where TEntityId : notnull
    {
        var partition = PartitionFor<TEntity>();
        if (!addedEntities.TryGetValue(partition, out var entities))
        {
            var added = new Dictionary<TEntityId, TEntity>();
            addedEntities.Add(partition, added);
            merges.Add(() => database.Merge(partition, added));
            entities = added;
        }
        return (Dictionary<TEntityId, TEntity>)entities;
    }

    Partition PartitionFor<TEntity>()
    {
        var isTenantScoped = typeof(ITenantScoped<TTenantId>).IsAssignableFrom(typeof(TEntity));
        return new Partition(typeof(TEntity), isTenantScoped ? tenant : null);
    }

    public Task Commit(CancellationToken cancellationToken)
    {
        foreach (var merge in merges) merge();
        merges.Clear();
        addedEntities.Clear();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        merges.Clear();
        addedEntities.Clear();
    }
}

public class EFUoWAdapter<TTenantId>(DbContext context, TTenantId tenant)
    : IUnitOfWork<TTenantId>, IEntitySource
where TTenantId : notnull
{
    public const string TenantProperty = "TenantId";

    async Task<TEntity?> IEntitySource.Find<TEntityId, TEntity>(TEntityId id)
    where TEntity : class
    {
        var entity = await context.Set<TEntity>().FindAsync(id);
        if (entity is null) return null;
        return BelongsToTenant(entity) ? entity : null;
    }

    async Task<IReadOnlyList<TEntity>> IEntitySource.All<TEntity>()
    {
        var query = context.Set<TEntity>().AsQueryable();
        if (IsTenantScoped<TEntity>()) query = query.Where(OwnedByTenant<TEntity>());

        var persisted = await query.ToListAsync();
        var pending = context.ChangeTracker.Entries<TEntity>()
            .Where(entry => entry.State == EntityState.Added)
            .Select(entry => entry.Entity)
            .Where(BelongsToTenant);

        return persisted.Concat(pending).ToList();
    }

    Expression<Func<TEntity, bool>> OwnedByTenant<TEntity>() where TEntity : class
    {
        var entity = Expression.Parameter(typeof(TEntity), "entity");
        var owner = Expression.Call(
            typeof(EF), nameof(EF.Property), [typeof(TTenantId)], entity, Expression.Constant(TenantProperty));

        return Expression.Lambda<Func<TEntity, bool>>(
            Expression.Equal(owner, Expression.Constant(tenant, typeof(TTenantId))), entity);
    }

    void IEntitySource.Track<TEntity>(TEntity entity)
    {
        var entry = context.Add(entity);
        if (IsTenantScoped<TEntity>()) entry.Property<TTenantId>(TenantProperty).CurrentValue = tenant;
    }

    bool BelongsToTenant<TEntity>(TEntity entity) where TEntity : class
    {
        if (!IsTenantScoped<TEntity>()) return true;
        var owner = context.Entry(entity).Property<TTenantId>(TenantProperty).CurrentValue;
        return EqualityComparer<TTenantId>.Default.Equals(owner, tenant);
    }

    static bool IsTenantScoped<TEntity>()
    {
        return typeof(ITenantScoped<TTenantId>).IsAssignableFrom(typeof(TEntity));
    }

    public async Task Commit(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
    }
}
