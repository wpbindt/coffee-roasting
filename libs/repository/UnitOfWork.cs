using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

public interface IUnitOfWork
{
    Task Commit(CancellationToken cancellationToken);
}

public class InMemoryUoW : IUnitOfWork, IDisposable
{
    internal Dictionary<TEntityId, TEntity> Pending<TEntityId, TEntity>()
    where TEntityId : notnull
    {
        return new Dictionary<TEntityId, TEntity>();
    }

    public async Task Commit(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
    }
}

public class EFUoWAdapter(DbContext context) : IUnitOfWork
{

    public async Task Commit(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
