using Reqnroll;

namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Turns the labels feature files use into the scenario's own objects, so no
/// step definition in any slice has to know that randomisation is happening.
/// </summary>
[Binding]
public sealed class ScenarioWorldTransforms(ScenarioWorld world)
{
    [StepArgumentTransformation]
    public RoasterContext ToRoaster(string label) => world.Roaster(label);
}
