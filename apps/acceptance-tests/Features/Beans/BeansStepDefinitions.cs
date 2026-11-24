using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

[Binding]
public sealed class BeansStepDefinitions(BeansDriver beans)
{
    [When("{string} adds a bean called {string}")]
    public async Task RoasterSeesNoBeans(RoasterContext roaster, string beanName)
    {
        await beans.AddBean(roaster, beanName);
    }

    [Then("{string} sees the following beans:")]
    public async Task RoasterSeesNoBeans(RoasterContext roaster, DataTable beans)
    { }

    [Then("{string} sees no beans")]
    public async Task RoasterSeesNoBeans(RoasterContext roaster)
    {
        var response = await beans.GetBeans(roaster);
        Assert.Equal(response, []);
    }
}