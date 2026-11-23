using Xunit;

namespace CoffeeRoasting.Repository;

public class InMemoryRepositoryTests
{
    [Fact]
    public async Task ItThrowsOnUnknownEntity()
    {
        using var unitOfWork = new InMemoryUoW();
        var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => repository.Get(1));
    }

    [Fact]
    public async Task ItGivesBackStoredEntity()
    {
        using var unitOfWork = new InMemoryUoW();
        var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);

        repository.Add(new TestEntity(9));
        var retrievedEntity = await repository.Get(9);

        Assert.Equal(9, retrievedEntity.Id);
    }

    [Fact]
    public async Task ItDoesNotShareUncommittedEntitiesWithOtherUnitsOfWork()
    {
        using (var unitOfWork = new InMemoryUoW())
        {
            var repository = new InMemoryRepository<int, TestEntity>(unitOfWork);
            repository.Add(new TestEntity(9));
        }

        using var otherUnitOfWork = new InMemoryUoW();
        var otherRepository = new InMemoryRepository<int, TestEntity>(otherUnitOfWork);

        await Assert.ThrowsAsync<UnknownEntity>(() => otherRepository.Get(9));
    }
}


class TestEntity(int id) : HasId<int>
{
    public int Id { get; } = id;
}
