using CoffeeRoasting.Backend.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public sealed class CoffeeRoastingDbContext(DbContextOptions<CoffeeRoastingDbContext> options)
    : DbContext(options), IRoasterData
{
    public DbSet<Roaster> Roasters => Set<Roaster>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoffeeRoastingDbContext).Assembly);
}
