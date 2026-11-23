namespace CoffeeRoasting.Repository;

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
