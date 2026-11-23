using Xunit;

namespace CoffeeRoasting.Repository;

public class InMemoryRepositoryTests
{
    [Fact]
    public async Task ItThrowsOnUnknownEntity()
    {
        var repository = new InMemoryRepository<int, TestEntity>();

        await Assert.ThrowsAsync<UnknownEntity>(() => repository.Get(1));
    }

    [Fact]
    public async Task ItGivesBackStoredEntity()
    {
        var repository = new InMemoryRepository<int, TestEntity>();

        repository.Add(new TestEntity(9));
        var retrievedEntity = await repository.Get(9);

        Assert.Equal(9, retrievedEntity.Id);
    }
}


class TestEntity(int id) : HasId<int>
{
    public int Id { get; } = id;
}
