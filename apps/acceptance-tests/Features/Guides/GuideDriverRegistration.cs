using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

[Binding]
public sealed class GuideDriverRegistration(IObjectContainer container)
{
    [BeforeScenario]
    public void RegisterDriver() =>
        container.RegisterDriverForTarget<IGuideDriver, UiGuideDriver, BackendGuideDriver>();
}
