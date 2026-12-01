using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

[Binding]
public sealed class BeansDriverRegistration(IObjectContainer container)
{
    [BeforeScenario]
    public void RegisterDriver()
    {
        container.RegisterDriverForTarget<IBeansDriver, UiBeansDriver, BackendBeansDriver>();
    }
}
