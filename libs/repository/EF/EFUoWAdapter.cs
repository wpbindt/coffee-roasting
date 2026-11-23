using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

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
