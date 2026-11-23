
using System.Data.Common;
using Microsoft.Extensions.DependencyInjection;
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

}


class TestEntity : HasId<int>
{
    public int Id { get; }
}
