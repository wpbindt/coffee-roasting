using Reqnroll;

namespace CoffeeRoasting.AcceptanceTests.Support;

[Binding]
public sealed class ScenarioWorldTransforms(ScenarioWorld world)
{
    [StepArgumentTransformation]
    public RoasterContext ToRoaster(string label) => world.Roaster(label);
}
