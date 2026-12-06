using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

[Binding]
public sealed class RoastingStepDefinitions(IRoastDriver roasts)
{

    [When(@"""(.*)"" roasts some coffee with the roaster settings set to (.*) and heat (.*)")]
    public async Task WhenRoastsSomeCoffee(RoasterContext roaster, RoastDuration duration, int heat) =>
        await roasts.AddRoast(roaster, duration.Value, heat, beanName: null);

    [When(@"""(.*)"" roasts ""(.*)"" with the roaster settings set to (.*) and heat (.*)")]
    public async Task WhenRoastsBean(RoasterContext roaster, string beanName, RoastDuration duration, int heat) =>
        await roasts.AddRoast(roaster, duration.Value, heat, beanName);

    [Then(@"I can see a roast with heat (.*) and duration (.*) in ""(.*)""'s roasts list")]
    public async Task ThenICanSeeARoast(int heat, RoastDuration duration, RoasterContext roaster) =>
        Assert.Contains(
            await roasts.RoastsOf(roaster),
            roast => roast.Heat == heat && roast.Duration == duration.Value);

    [Then(@"I can see a roast of ""(.*)"" with heat (.*) and duration (.*) in ""(.*)""'s roasts list")]
    public async Task ThenICanSeeARoastOf(string beanName, int heat, RoastDuration duration, RoasterContext roaster) =>
        Assert.Contains(
            await roasts.RoastsOf(roaster),
            roast => roast.BeanName == beanName && roast.Heat == heat && roast.Duration == duration.Value);

    [Then(@"I can see a roast with no bean in ""(.*)""'s roasts list")]
    public async Task ThenICanSeeARoastWithNoBean(RoasterContext roaster) =>
        Assert.Contains(await roasts.RoastsOf(roaster), roast => roast.BeanName is null);

    [Then(@"""(.*)"" cannot roast some coffee with the roaster settings set to (.*) and heat (.*)")]
    public async Task ThenCannotRoast(RoasterContext roaster, RoastDuration duration, int heat) =>
        await Assert.ThrowsAsync<RoastRejected>(
            () => roasts.AddRoast(roaster, duration.Value, heat, beanName: null));

    [Then(@"""(.*)"" cannot roast ""(.*)"" with the roaster settings set to (.*) and heat (.*)")]
    public async Task ThenCannotRoastBean(RoasterContext roaster, string beanName, RoastDuration duration, int heat) =>
        await Assert.ThrowsAsync<RoastRejected>(
            () => roasts.AddRoast(roaster, duration.Value, heat, beanName));

    [Then(@"""(.*)"" can see a roast was done at ""(.*)""")]
    public async Task ThenRoastWasDoneAt(RoasterContext roaster, DateTimeOffset roastedAt) =>
        Assert.Contains(await roasts.RoastsOf(roaster), roast => roast.RoastedAt == roastedAt);
}
