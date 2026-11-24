using CoffeeRoasting.AcceptanceTests.Support;
using Reqnroll;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

[Binding]
public sealed class BeansStepDefinitions
{
    [Then("{string} sees no beans")]
    public async Task RoasterSeesNoBeans(RoasterContext roaster)
    {
        
    }
}