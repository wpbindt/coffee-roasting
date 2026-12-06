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
