namespace CoffeeRoasting.Repository;

public class InMemoryRepositoryTests
    : RepositoryTests<InMemoryUoW<string>, string, TestEntity, TenantScopedTestEntity>
{
    readonly InMemoryDatabase database = new();

    protected override string TenantA => "tenant-a";
    protected override string TenantB => "tenant-b";

    protected override InMemoryUoW<string> Open(string tenant)
    {
        return new InMemoryUoW<string>(database, tenant);
    }

    protected override IRepository<int, TEntity> RepositoryFor<TEntity>(InMemoryUoW<string> unitOfWork)
    {
        return new InMemoryRepository<int, TEntity>(unitOfWork);
    }

    protected override TestEntity PlatformEntity(int id)
    {
        return new TestEntity(id);
    }

    protected override TenantScopedTestEntity TenantScopedEntity(int id)
    {
        return new TenantScopedTestEntity(id);
    }
}


public class TestEntity(int id) : HasId<int>
{
    public int Id { get; } = id;
}


public class TenantScopedTestEntity(int id) : HasId<int>, ITenantScoped<string>
{
    public int Id { get; } = id;
}
