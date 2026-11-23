using CoffeeRoasting.Repository;

public sealed class InMemoryRepository<TEntityId, TEntity>(IEntityStore entities) : IRepository<TEntityId, TEntity>
where TEntity : class, HasId<TEntityId>
where TEntityId : notnull
{
    public Task<TEntity> Get(TEntityId id)
    {
        var entity = entities.Find<TEntityId, TEntity>(id);
        if (entity is null) throw new UnknownEntity();
        return Task.FromResult(entity);
    }

    public Task<IReadOnlyList<TEntity>> All()
    {
        return Task.FromResult(entities.All<TEntityId, TEntity>());
    }

    public void Add(TEntity entity)
    {
        entities.Track<TEntityId, TEntity>(entity);
    }
}
