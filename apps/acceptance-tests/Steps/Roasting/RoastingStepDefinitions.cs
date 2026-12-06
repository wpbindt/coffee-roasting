using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

[Binding]
public sealed class RoastingStepDefinitions(IRoastDriver roasts)
{

    [When(@"""(.*)"" roasts ""(.*)"" with the roaster settings set to (.*) and heat (.*)")]
    public async Task WhenRoastsSomeCoffee(RoasterContext roaster, BeanContext bean, RoastDuration duration, int heat) =>
        await roasts.AddRoast(roaster, duration.Value, heat, bean);

    [Then(@"I can see a roast of ""(.*)"" with heat (.*) and duration (.*) in ""(.*)""'s roasts list")]
    public async Task ThenICanSeeARoast(BeanContext bean, int heat, RoastDuration duration, RoasterContext roaster) =>
        Assert.Contains(
            await roasts.RoastsOf(roaster),
            roast => roast.BeanName == bean.Name && roast.Heat == heat && roast.Duration == duration.Value);

    [Then(@"""(.*)"" cannot roast ""(.*)"" with the roaster settings set to (.*) and heat (.*)")]
    public async Task ThenCannotRoast(RoasterContext roaster, BeanContext bean, RoastDuration duration, int heat) =>
        await Assert.ThrowsAsync<RoastRejected>(
            () => roasts.AddRoast(roaster, duration.Value, heat, bean));

    [Then(@"""(.*)"" can see a roast was done at ""(.*)""")]
    public async Task ThenRoastWasDoneAt(RoasterContext roaster, DateTimeOffset roastedAt) =>
        Assert.Contains(await roasts.RoastsOf(roaster), roast => roast.RoastedAt == roastedAt);
}
