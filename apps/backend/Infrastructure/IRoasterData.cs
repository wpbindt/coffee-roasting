using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

/// <summary>
/// The slice of the database a handler is allowed to touch. Declaring this
/// rather than the whole context is what makes a handler's signature say which
/// entities it deals with.
///
/// <para>
/// Every such interface resolves to the same scoped context, so a handler that
/// takes two of them still commits both through one transaction.
/// </para>
/// </summary>
public interface IRoasterData
{
    DbSet<Roaster> Roasters { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
