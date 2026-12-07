using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Repository;

public class EFRepositoryTests
    : RepositoryTests<EFUoWAdapter<Guid>, Guid, EFTestEntity, EFTenantScopedTestEntity>
{
    const string ConnectionString =
        "Server=localhost,1433;Database=CoffeeRoastingRepositoryTests;User Id=sa;Password=CoffeeRoasting1!;TrustServerCertificate=True";

    public EFRepositoryTests()
    {
        using var context = NewContext();
        context.Database.EnsureCreated();
        context.Database.ExecuteSqlRaw($"delete from {nameof(EFTestEntity)}; delete from {nameof(EFTenantScopedTestEntity)};");
    }

    protected override Guid TenantA => new("aaaaaaaa-0000-0000-0000-000000000000");
    protected override Guid TenantB => new("bbbbbbbb-0000-0000-0000-000000000000");

    protected override EFUoWAdapter<Guid> Open(Guid tenant)
    {
        return new EFUoWAdapter<Guid>(NewContext(), tenant);
    }

    protected override IRepository<int, TEntity> RepositoryFor<TEntity>(EFUoWAdapter<Guid> unitOfWork)
    {
        return new EFRepository<Guid, int, TEntity>(unitOfWork);
    }

    protected override EFTestEntity PlatformEntity(int id)
    {
        return new EFTestEntity(id);
    }

    protected override EFTenantScopedTestEntity TenantScopedEntity(int id)
    {
        return new EFTenantScopedTestEntity(id);
    }

    static TestDbContext NewContext()
    {
        return new TestDbContext(new DbContextOptionsBuilder<TestDbContext>().UseSqlServer(ConnectionString).Options);
    }
}


public sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EFTestEntity>().HasKey(entity => entity.Id);
        modelBuilder.Entity<EFTestEntity>().Property(entity => entity.Id).ValueGeneratedNever();

        modelBuilder.Entity<EFTenantScopedTestEntity>().HasKey(entity => entity.Id);
        modelBuilder.Entity<EFTenantScopedTestEntity>().Property(entity => entity.Id).ValueGeneratedNever();
        modelBuilder.Entity<EFTenantScopedTestEntity>().Property<Guid>(EFUoWAdapter<Guid>.TenantProperty);
    }
}


public class EFTestEntity(int id) : HasId<int>
{
    public int Id { get; } = id;
}


public class EFTenantScopedTestEntity(int id) : HasId<int>, ITenantScoped<Guid>
{
    public int Id { get; } = id;
}
