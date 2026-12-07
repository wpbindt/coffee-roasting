namespace CoffeeRoasting.Repository;

public class AlreadyCommitted : Exception;

public interface IEntityTables<TTenantId>
where TTenantId : notnull
{
    IEntityTable<TEntityId, TEntity> Table<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    Task Save(CancellationToken cancellationToken);
}

public sealed class UnitOfWork<TTenantId>(IEntityTables<TTenantId> tables)
where TTenantId : notnull
{
    readonly Dictionary<Type, object> repositories = new();
    bool committed;

    public IRepository<TEntityId, TEntity> Repository<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>
    {
        if (!repositories.TryGetValue(typeof(TEntity), out var repository))
        {
            repository = new Repository<TEntityId, TEntity>(tables.Table<TEntityId, TEntity>());
            repositories.Add(typeof(TEntity), repository);
        }

        return (IRepository<TEntityId, TEntity>)repository;
    }

    public async Task Commit(CancellationToken cancellationToken)
    {
        if (committed) throw new AlreadyCommitted();
        committed = true;

        foreach (var repository in Pending()) await repository.Flush();
        await tables.Save(cancellationToken);
    }

    IEnumerable<IPendingChanges> Pending()
    {
        return repositories.Values.Cast<IPendingChanges>();
    }
}
