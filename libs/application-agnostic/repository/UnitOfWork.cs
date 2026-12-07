namespace CoffeeRoasting.Repository;

public interface IUnitOfWork<TTenantId> : IDisposable
where TTenantId : notnull
{
    IRepository<TEntityId, TEntity> Repository<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    Task Commit(CancellationToken cancellationToken);
}

public interface IUnitOfWork<TSelf, TTenantId> : IUnitOfWork<TTenantId>
where TSelf : IUnitOfWork<TSelf, TTenantId>
where TTenantId : notnull
{
    static abstract TSelf Open(TTenantId tenant);
}

public abstract class UnitOfWork<TTenantId> : IUnitOfWork<TTenantId>
where TTenantId : notnull
{
    readonly Dictionary<Type, object> repositories = new();

    public IRepository<TEntityId, TEntity> Repository<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>
    {
        if (!repositories.TryGetValue(typeof(TEntity), out var repository))
        {
            repository = new Repository<TEntityId, TEntity>(Table<TEntityId, TEntity>());
            repositories.Add(typeof(TEntity), repository);
        }

        return (IRepository<TEntityId, TEntity>)repository;
    }

    protected abstract IEntityTable<TEntityId, TEntity> Table<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    protected abstract Task Save(CancellationToken cancellationToken);

    public async Task Commit(CancellationToken cancellationToken)
    {
        foreach (var repository in Pending()) await repository.Flush();
        await Save(cancellationToken);
        Discard();
    }

    public void Dispose()
    {
        Discard();
        repositories.Clear();
    }

    void Discard()
    {
        foreach (var repository in Pending()) repository.Discard();
    }

    IEnumerable<IPendingChanges> Pending()
    {
        return repositories.Values.Cast<IPendingChanges>();
    }
}
