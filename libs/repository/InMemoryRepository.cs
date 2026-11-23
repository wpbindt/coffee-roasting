using CoffeeRoasting.Repository;

public sealed class InMemoryRepository<TEntityId, TEntity>(IEntityStore store) : IRepository<TEntityId, TEntity>
where TEntity : HasId<TEntityId>
where TEntityId : notnull
{
    Dictionary<TEntityId, TEntity> Entities => store.Entities<TEntityId, TEntity>();

    public async Task<TEntity> Get(TEntityId id)
    {
        if (!Entities.ContainsKey(id)) throw new UnknownEntity();
        var entity = Entities[id];
        return entity;
    }

    public void Add(TEntity entity)
    {
        Entities.Add(entity.Id, entity);
    }
}
