using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

[Binding]
public sealed class BeansStepDefinitions(IBeansDriver beans)
{
    [When("{string} adds a bean called {string}")]
    public async Task RoasterAddsABeanCalled(RoasterContext roaster, string beanName)
    {
        await beans.AddBean(roaster, beanName);
    }

    [Then("{string} sees the following beans:")]
    public async Task RoasterSeesTheFollowingBeans(RoasterContext roaster, DataTable expectedBeans)
    {
        var expectedBeanNames = expectedBeans.Rows.Select(row => row["Name"]).Order();
        var actualBeanNames = (await beans.GetBeans(roaster)).Order();
        Assert.Equal(expectedBeanNames, actualBeanNames);
    }
}
