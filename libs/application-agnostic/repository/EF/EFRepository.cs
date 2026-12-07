namespace CoffeeRoasting.Repository;

public sealed class EFRepository<TTenantId, TEntityId, TEntity>(EFUoWAdapter<TTenantId> entities)
    : IRepository<TEntityId, TEntity>
where TTenantId : notnull
where TEntityId : notnull
where TEntity : class, HasId<TEntityId>
{
    public async Task<TEntity> Get(TEntityId id)
    {
        var entity = await entities.Find<TEntityId, TEntity>(id);
        if (entity is null) throw new UnknownEntity();
        return entity;
    }

    public Task<IReadOnlyList<TEntity>> All()
    {
        return entities.All<TEntity>();
    }

    public void Add(TEntity entity)
    {
        entities.Track(entity);
    }
}
