using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public interface IRoasterData
{
    DbSet<Roaster> Roasters { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
