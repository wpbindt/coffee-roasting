using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

[Binding]
public sealed class BeansStepDefinitions(IBeansDriver beans, ScenarioWorld world)
{
    [When("{string} adds a bean:")]
    public async Task RoasterAddsABean(RoasterContext roaster, DataTable newBean)
    {
        await beans.AddBean(roaster, world.Bean(newBean.Rows.Single()["Name"]));
    }

    [Then("{string} sees the following beans:")]
    public async Task RoasterSeesTheFollowingBeans(RoasterContext roaster, DataTable expectedBeans)
    {
        var expectedBeanNames = expectedBeans.Rows.Select(row => row["Name"]).Order();
        var actualBeanNames = (await beans.GetBeans(roaster)).Order();
        Assert.Equal(expectedBeanNames, actualBeanNames);
    }
}
