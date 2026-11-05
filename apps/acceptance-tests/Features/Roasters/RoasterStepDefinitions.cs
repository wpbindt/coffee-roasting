using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

[Binding]
public sealed class RoasterStepDefinitions(RoasterDriver roasterDriver)
{
    [Then("I see {int} roasters in the application")]
    public async Task ThenISeeNumRoastersInTheApplication(int roasters)
    {
        var count = await roasterDriver.CountRoasters();
        Assert.True(count == roasters, $"expected to find {roasters} roasters, got {count}");
    }
}
