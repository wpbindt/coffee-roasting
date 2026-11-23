using Xunit;

namespace CoffeeRoasting.Repository;

public class InMemoryRepositoryTests
{
    [Fact]
    public async Task ItThrowsOnUnknownEntity()
    {
        using var unitOfWork = new InMemoryUoW<string>(new InMemoryDatabase(), "tenant-a");
        var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => repository.Get(1));
    }

    [Fact]
    public async Task ItGivesBackStoredEntity()
    {
        using var unitOfWork = new InMemoryUoW<string>(new InMemoryDatabase(), "tenant-a");
        var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);

        repository.Add(new TestEntity(9));
        var retrievedEntity = await repository.Get(9);

        Assert.Equal(9, retrievedEntity.Id);
    }

    [Fact]
    public async Task ItDoesNotShareUncommittedEntitiesWithOtherUnitsOfWork()
    {
        var database = new InMemoryDatabase();

        using (var unitOfWork = new InMemoryUoW<string>(database, "tenant-a"))
        {
            var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);
            repository.Add(new TestEntity(9));
        }

        using var otherUnitOfWork = new InMemoryUoW<string>(database, "tenant-a");
        var otherRepository = new InMemoryRepository<int, TestEntity>(otherUnitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => otherRepository.Get(9));
    }

    [Fact]
    public async Task ItSharesCommittedEntitiesWithOtherUnitsOfWork()
    {
        var database = new InMemoryDatabase();

        using (var unitOfWork = new InMemoryUoW<string>(database, "tenant-a"))
        {
            var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);
            repository.Add(new TestEntity(9));
            await unitOfWork.Commit(CancellationToken.None);
        }

        using var otherUnitOfWork = new InMemoryUoW<string>(database, "tenant-a");
        var otherRepository = new InMemoryRepository<int, TestEntity>(otherUnitOfWork);

        var retrievedEntity = await otherRepository.Get(9);

        Assert.Equal(9, retrievedEntity.Id);
    }

    [Fact]
    public async Task ItIsolatesTenantScopedEntitiesBetweenTenants()
    {
        using (var unitOfWork = InMemoryUoW<string>.Open("tenant-a"))
        {
            var repository = new InMemoryRepository<int, TenantScopedTestEntity>(unitOfWork);
            repository.Add(new TenantScopedTestEntity(9));
            await unitOfWork.Commit(CancellationToken.None);
        }

        using var otherUnitOfWork = InMemoryUoW<string>.Open("tenant-b");
        var otherRepository = new InMemoryRepository<int, TenantScopedTestEntity>(otherUnitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => otherRepository.Get(9));
    }

    [Fact]
    public async Task ItCommitsPlatformAndTenantScopedEntitiesTogether()
    {
        using (var unitOfWork = InMemoryUoW<string>.Open("tenant-c"))
        {
            var platformRepository = new InMemoryRepository<int, TestEntity>(unitOfWork);
            var tenantRepository = new InMemoryRepository<int, TenantScopedTestEntity>(unitOfWork);

            platformRepository.Add(new TestEntity(42));
            tenantRepository.Add(new TenantScopedTestEntity(42));

            await unitOfWork.Commit(CancellationToken.None);
        }

        using var otherUnitOfWork = InMemoryUoW<string>.Open("tenant-c");
        var otherPlatformRepository = new InMemoryRepository<int, TestEntity>(otherUnitOfWork);
        var otherTenantRepository = new InMemoryRepository<int, TenantScopedTestEntity>(otherUnitOfWork);

        var platformEntity = await otherPlatformRepository.Get(42);
        var tenantEntity = await otherTenantRepository.Get(42);

        Assert.Equal(42, platformEntity.Id);
        Assert.Equal(42, tenantEntity.Id);
    }
}


class TestEntity(int id) : HasId<int>
{
    public int Id { get; } = id;
}


class TenantScopedTestEntity(int id) : HasId<int>, ITenantScoped<string>
{
    public int Id { get; } = id;
}
