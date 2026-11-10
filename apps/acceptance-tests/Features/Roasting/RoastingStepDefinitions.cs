using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

[Binding]
public sealed class RoastingStepDefinitions(IRoastDriver roasts)
{

    [When(@"""(.*)"" roasts some coffee with the roaster settings set to (.*) and heat (.*)")]
    public async Task WhenRoastsSomeCoffee(RoasterContext roaster, RoastDuration duration, int heat) =>
        await roasts.AddRoast(roaster, duration.Value, heat);

    [Then(@"I can see a roast with heat (.*) and duration (.*) in ""(.*)""'s roasts list")]
    public async Task ThenICanSeeARoast(int heat, RoastDuration duration, RoasterContext roaster) =>
        Assert.Contains(
            await roasts.RoastsOf(roaster),
            roast => roast.Heat == heat && roast.Duration == duration.Value);

    [Then(@"""(.*)"" cannot roast some coffee with the roaster settings set to (.*) and heat (.*)")]
    public async Task ThenCannotRoast(RoasterContext roaster, RoastDuration duration, int heat) =>
        await Assert.ThrowsAsync<RoastRejected>(
            () => roasts.AddRoast(roaster, duration.Value, heat));

    [Then(@"""(.*)"" can see a roast was done at ""(.*)""")]
    public async Task ThenRoastWasDoneAt(RoasterContext roaster, DateTimeOffset roastedAt) =>
        Assert.Contains(await roasts.RoastsOf(roaster), roast => roast.RoastedAt == roastedAt);
}
