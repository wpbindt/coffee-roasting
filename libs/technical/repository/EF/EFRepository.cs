namespace CoffeeRoasting.Repository;

public interface IEntitySource
{
    Task<TEntity?> Find<TEntityId, TEntity>(TEntityId id)
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    Task<IReadOnlyList<TEntity>> All<TEntity>() where TEntity : class;

    void Track<TEntity>(TEntity entity) where TEntity : class;
}

public sealed class EFRepository<TEntityId, TEntity>(IEntitySource entities) : IRepository<TEntityId, TEntity>
where TEntity : class, HasId<TEntityId>
where TEntityId : notnull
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
