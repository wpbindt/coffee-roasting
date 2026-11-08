namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class ScenarioWorld
{
    private readonly Dictionary<string, RoasterContext> _roasters = new();

    public RoasterContext Roaster(string label) =>
        _roasters.TryGetValue(label, out var roaster)
            ? roaster
            : _roasters[label] = new RoasterContext(label);
}
