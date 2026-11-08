using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasters;

[Binding]
public sealed class RoasterStepDefinitions(RoasterDriver roasters)
{
    [Given("I add a roaster named {string}")]
    public async Task GivenIAddARoasterNamed(RoasterContext roaster) =>
        roaster.Id = (await roasters.AddRoaster(roaster.Name)).Id;

    [Then("I see exactly {int} roasters named {string}")]
    public async Task ThenISeeExactlyNumRoasterNamed(int expected, RoasterContext roaster) =>
        Assert.Equal(expected, await roasters.CountRoastersNamed(roaster.Name));
}
