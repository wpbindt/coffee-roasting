namespace CoffeeRoasting.Repository;

public sealed class InMemoryUoW<TTenantId> : UnitOfWork<TTenantId>, IUnitOfWork<InMemoryUoW<TTenantId>, TTenantId>
where TTenantId : notnull
{
    static readonly InMemoryDatabase SharedDatabase = new();

    readonly InMemoryDatabase database;
    readonly TTenantId tenant;

    public InMemoryUoW(InMemoryDatabase database, TTenantId tenant)
    {
        this.database = database;
        this.tenant = tenant;
    }

    public static InMemoryUoW<TTenantId> Open(TTenantId tenant)
    {
        return new InMemoryUoW<TTenantId>(SharedDatabase, tenant);
    }

    protected override IEntityTable<TEntityId, TEntity> Table<TEntityId, TEntity>()
    {
        return new InMemoryTable<TTenantId, TEntityId, TEntity>(database, tenant);
    }

    protected override Task Save(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
