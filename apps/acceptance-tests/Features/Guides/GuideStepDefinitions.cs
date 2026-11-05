using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

[Binding]
public sealed class GuideStepDefinitions(IGuideDriver guides)
{
    [Given("I am on the homepage")]
    public async Task GivenIAmOnTheHomepage() => await guides.OpenHomepage();

    [Then("I can find a guide to coffee roasting")]
    public async Task ThenICanFindAGuideToCoffeeRoasting()
    {
        var count = await guides.CountGuidesToCoffeeRoasting();
        Assert.True(count == 1, $"expected to find exactly one guide to coffee roasting, but found {count}");
    }
}
