using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public interface IRoastData
{
    DbSet<Roast> Roasts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
