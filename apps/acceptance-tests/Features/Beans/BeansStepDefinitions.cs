using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

[Binding]
public sealed class BeansStepDefinitions(BeansDriver beans)
{
    [When("{string} adds a bean called {string}")]
    public async Task RoasterAddsABeanCalled(RoasterContext roaster, string beanName)
    {
        await beans.AddBean(roaster, beanName);
    }

    [Then("{string} sees the following beans:")]
    public async Task RoasterSeesTheFollowingBeans(RoasterContext roaster, DataTable expectedBeans)
    {
        var response = await beans.GetBeans(roaster);
        var expectedBeanNames = expectedBeans.Rows.Select(row => row["Name"]).ToList();
        Assert.Equal(response!, expectedBeanNames);
    }

    [Then("{string} sees no beans")]
    public async Task RoasterSeesNoBeans(RoasterContext roaster)
    {
        var response = await beans.GetBeans(roaster);
        Assert.Equal(response, []);
    }
}
