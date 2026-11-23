using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

public interface IUnitOfWork<TSelf, TTenantId> : IDisposable
where TSelf : IUnitOfWork<TSelf, TTenantId>
where TTenantId : notnull
{
    static abstract TSelf Open(TTenantId tenant);
    Task Commit(CancellationToken cancellationToken);
}

public interface IEntityStore
{
    Dictionary<TEntityId, TEntity> Entities<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : HasId<TEntityId>;
}

public sealed class InMemoryUoW<TTenantId> : IUnitOfWork<InMemoryUoW<TTenantId>, TTenantId>, IEntityStore
where TTenantId : notnull
{
    static readonly InMemoryDatabase SharedDatabase = new();

    readonly InMemoryDatabase database;
    readonly TTenantId tenant;
    readonly Dictionary<Partition, object> pendingEntities = new();

    public InMemoryUoW(InMemoryDatabase database, TTenantId tenant)
    {
        this.database = database;
        this.tenant = tenant;
    }

    public static InMemoryUoW<TTenantId> Open(TTenantId tenant)
    {
        return new InMemoryUoW<TTenantId>(SharedDatabase, tenant);
    }

    Dictionary<TEntityId, TEntity> IEntityStore.Entities<TEntityId, TEntity>()
    {
        var partition = PartitionFor<TEntity>();
        if (!pendingEntities.TryGetValue(partition, out var entities))
        {
            entities = database.Read<TEntityId, TEntity>(partition);
            pendingEntities.Add(partition, entities);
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
        foreach (var (partition, entities) in pendingEntities) database.Write(partition, entities);
        pendingEntities.Clear();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        pendingEntities.Clear();
    }
}

public class EFUoWAdapter<TTenantId>(DbContext context) : IUnitOfWork<EFUoWAdapter<TTenantId>, TTenantId>
where TTenantId : notnull
{
    public static EFUoWAdapter<TTenantId> Open(TTenantId tenant)
    {
        throw new NotSupportedException(
            $"{nameof(EFUoWAdapter<TTenantId>)} cannot be opened from a tenant alone; it requires a DbContext.");
    }

    public async Task Commit(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
    }
}
