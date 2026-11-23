namespace CoffeeRoasting.Repository;

public interface IEntityStore
{
    TEntity? Find<TEntityId, TEntity>(TEntityId id)
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    IReadOnlyList<TEntity> All<TEntityId, TEntity>()
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;

    void Track<TEntityId, TEntity>(TEntity entity)
    where TEntityId : notnull
    where TEntity : class, HasId<TEntityId>;
}
