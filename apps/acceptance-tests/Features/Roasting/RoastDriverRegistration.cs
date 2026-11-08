using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

[Binding]
public sealed class RoastDriverRegistration(IObjectContainer container)
{
    [BeforeScenario]
    public void RegisterDriver() =>
        container.RegisterDriverForTarget<IRoastDriver, UiRoastDriver, BackendRoastDriver>();
}
