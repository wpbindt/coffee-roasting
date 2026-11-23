using Xunit;

namespace CoffeeRoasting.Repository;

public class InMemoryRepositoryTests
{
    [Fact]
    public async Task ItThrowsOnUnknownEntity()
    {
        using var unitOfWork = new InMemoryUoW(new InMemoryDatabase());
        var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => repository.Get(1));
    }

    [Fact]
    public async Task ItGivesBackStoredEntity()
    {
        using var unitOfWork = new InMemoryUoW(new InMemoryDatabase());
        var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);

        repository.Add(new TestEntity(9));
        var retrievedEntity = await repository.Get(9);

        Assert.Equal(9, retrievedEntity.Id);
    }

    [Fact]
    public async Task ItDoesNotShareUncommittedEntitiesWithOtherUnitsOfWork()
    {
        var database = new InMemoryDatabase();

        using (var unitOfWork = new InMemoryUoW(database))
        {
            var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);
            repository.Add(new TestEntity(9));
        }

        using var otherUnitOfWork = new InMemoryUoW(database);
        var otherRepository = new InMemoryRepository<int, TestEntity>(otherUnitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => otherRepository.Get(9));
    }

    [Fact]
    public async Task ItSharesCommittedEntitiesWithOtherUnitsOfWork()
    {
        var database = new InMemoryDatabase();

        using (var unitOfWork = new InMemoryUoW(database))
        {
            var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);
            repository.Add(new TestEntity(9));
            await unitOfWork.Commit(CancellationToken.None);
        }

        using var otherUnitOfWork = new InMemoryUoW(database);
        var otherRepository = new InMemoryRepository<int, TestEntity>(otherUnitOfWork);

        var retrievedEntity = await otherRepository.Get(9);

        Assert.Equal(9, retrievedEntity.Id);
    }
}


class TestEntity(int id) : HasId<int>
{
    public int Id { get; } = id;
}
