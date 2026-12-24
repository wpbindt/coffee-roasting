using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Reqnroll.Assist;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

[Binding]
public sealed class BeansStepDefinitions(IBeansDriver beans, ScenarioWorld world)
{
    [When("{string} adds a bean:")]
    public async Task RoasterAddsABean(RoasterContext roaster, DataTable newBean)
    {
        var row = newBean.Rows.Single();
        row.TryGetValue("Variety", out var variety);
        row.TryGetValue("Process", out var process);
        row.TryGetValue("Origin", out var origin);
        var name = row["Name"];

        world.NewBean(name, variety, process, origin);
        await beans.AddBean(roaster, world.Bean(name));
    }

    [Then("{string} sees the following beans:")]
    public async Task RoasterSeesTheFollowingBeans(RoasterContext roaster, DataTable expectedBeans)
    {
        expectedBeans.CompareToSet(await beans.GetBeans(roaster));
    }
}
