using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

public class EFUoWAdapter<TTenantId>(DbContext context, TTenantId tenant) : UnitOfWork<TTenantId>
where TTenantId : notnull
{
    public const string TenantProperty = "TenantId";

    protected override IEntityTable<TEntityId, TEntity> Table<TEntityId, TEntity>()
    {
        return new EFTable<TTenantId, TEntityId, TEntity>(context, tenant);
    }

    protected override Task Save(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
