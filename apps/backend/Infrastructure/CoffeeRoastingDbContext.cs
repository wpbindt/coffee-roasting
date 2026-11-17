using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Server;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public sealed class CoffeeRoastingDbContext(
    DbContextOptions<CoffeeRoastingDbContext> options,
    CurrentTenant<Guid> currentRoaster)
    : DbContext(options), IRoasterData, IRoastData
{
    public DbSet<Roaster> Roasters => Set<Roaster>();

    public DbSet<Roast> Roasts => Set<Roast>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var added in ChangeTracker.Entries<Roast>().Where(entry => entry.State == EntityState.Added))
        {
            added.Property<Guid>(RoastConfiguration.RoasterId).CurrentValue = currentRoaster.Tenant;
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoffeeRoastingDbContext).Assembly);

        modelBuilder.Entity<Roast>().HasQueryFilter(
            roast => EF.Property<Guid>(roast, RoastConfiguration.RoasterId) == currentRoaster.Tenant);
    }
}
