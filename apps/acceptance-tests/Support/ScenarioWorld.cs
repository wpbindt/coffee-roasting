namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// What the running scenario knows. BoDi builds one per scenario, so anything
/// held here is scenario-scoped by construction and shared across every slice
/// taking part in that scenario.
/// </summary>
public sealed class ScenarioWorld
{
    private readonly Dictionary<string, RoasterContext> _roasters = new();

    /// <summary>
    /// The roaster this scenario means by <paramref name="label"/>, minting it
    /// on first mention. Stable within a scenario, unique across them.
    /// </summary>
    public RoasterContext Roaster(string label) =>
        _roasters.TryGetValue(label, out var roaster)
            ? roaster
            : _roasters[label] = new RoasterContext(label);
}
