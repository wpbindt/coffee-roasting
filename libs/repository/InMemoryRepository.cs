using CoffeeRoasting.Repository;

public sealed class InMemoryRepository<TEntityId, TEntity> : IRepository<TEntityId, TEntity>
where TEntity : HasId<TEntityId>
{
    public async Task<TEntity> Get(TEntityId id)
    {
        throw new UnknownEntity();
    }

    public void Add(TEntity entity)
    {
        throw new NotImplementedException();
    }
}
