using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public interface IUnitOfWork
{
    Task Commit(CancellationToken cancellationToken);
}

public class EFUoWAdapter(DbContext context) : IUnitOfWork
{

    public async Task Commit(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
