using Reqnroll;

namespace CoffeeRoasting.AcceptanceTests.Support;

[Binding]
public sealed class ClockStepDefinitions(ClockDriver clock)
{
    [Given(@"The time is ""(.*)"" on ""(.*)""'s watch")]
    public async Task GivenTheTimeIs(DateTimeOffset time, RoasterContext roaster) =>
        await clock.SetTime(roaster, time);
}
