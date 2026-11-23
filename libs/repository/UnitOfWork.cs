using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

public interface IUnitOfWork
{
    Task Commit(CancellationToken cancellationToken);
}

public class InMemoryUoW(InMemoryDatabase database) : IUnitOfWork, IDisposable
{
    readonly Dictionary<Type, object> pendingEntities = new();

    internal Dictionary<TEntityId, TEntity> Pending<TEntityId, TEntity>()
    where TEntityId : notnull
    {
        if (!pendingEntities.TryGetValue(typeof(TEntity), out var entities))
        {
            entities = database.Read<TEntityId, TEntity>();
            pendingEntities.Add(typeof(TEntity), entities);
        }
        return (Dictionary<TEntityId, TEntity>)entities;
    }

    public Task Commit(CancellationToken cancellationToken)
    {
        foreach (var (entityType, entities) in pendingEntities) database.Write(entityType, entities);
        pendingEntities.Clear();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        pendingEntities.Clear();
    }
}

public class EFUoWAdapter(DbContext context) : IUnitOfWork
{

    public async Task Commit(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
