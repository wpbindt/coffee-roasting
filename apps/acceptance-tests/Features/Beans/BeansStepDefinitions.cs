using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

[Binding]
public sealed class BeansStepDefinitions(BeansDriver beans)
{
    [Then("{string} sees no beans")]
    public async Task RoasterSeesNoBeans(RoasterContext roaster)
    {
        var response = await beans.GetBeans(roaster);
        Assert.Equal(response, []);
    }
}