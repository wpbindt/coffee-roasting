namespace CoffeeRoasting.Repository;


public sealed record TenantAwareId<TTenantId, TEntityId>(TTenantId TenantId, TEntityId EntityId);

public interface IHasId<TEntityId>
{
    TEntityId Id { get; }
}

public sealed record StoredEntity<TTenantId, TEntityId, TEntity>(TenantAwareId<TTenantId, TEntityId> Id, TEntity Entity) : IHasId<TenantAwareId<TTenantId, TEntityId>>;


public interface IRepository<TEntityId, TEntity>
where TEntity : IHasId<TEntityId>
{
    Task<TEntity> Get(TEntityId id);

    void Add(TEntity entity);
}

public class TenantAwareRepositoryAdapter<TTenantId, TEntityId, TEntity>(TTenantId tenantId, TenantAwareRepository<TTenantId, TEntityId, TEntity> wrapped) : IRepository<TEntityId, TEntity>
where TEntity : IHasId<TEntityId>
{
    public async Task<TEntity> Get(TEntityId id)
    {
        return (await wrapped.Get(new TenantAwareId<TTenantId, TEntityId>(tenantId, id))).Entity;
    }

    public void Add(TEntity entity)
    {
        wrapped.Add(new StoredEntity<TTenantId, TEntityId, TEntity>(new TenantAwareId<TTenantId, TEntityId>(tenantId, entity.Id), entity));
    }

}

public class TenantAwareRepository<TTenantId, TEntityId, TEntity> : IRepository<TenantAwareId<TTenantId, TEntityId>, StoredEntity<TTenantId, TEntityId, TEntity>>
{
    public async Task<StoredEntity<TTenantId, TEntityId, TEntity>> Get(TenantAwareId<TTenantId, TEntityId> id)
    {
        throw new NotImplementedException();
    }

    public void Add(StoredEntity<TTenantId, TEntityId, TEntity> entity)
    {
        throw new NotImplementedException();
    }

}