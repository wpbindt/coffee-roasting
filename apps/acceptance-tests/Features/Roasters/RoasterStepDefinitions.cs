using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasters;

[Binding]
public sealed class RoasterStepDefinitions(RoasterDriver roasters)
{
    [Given("I add a roaster named {string}")]
    public async Task GivenIAddARoasterNamed(RoasterContext roaster) =>
        await roasters.AddRoaster(roaster.Name);

    [Then("I see exactly one roaster named {string}")]
    public async Task ThenISeeExactlyOneRoasterNamed(RoasterContext roaster)
    {
        var count = await roasters.CountRoastersNamed(roaster.Name);
        Assert.True(count == 1, $"expected exactly one roaster named {roaster.Name}, but found {count}");
    }
}
