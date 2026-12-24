namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class ScenarioWorld
{
    private readonly Dictionary<string, RoasterContext> _roasters = new();
    private readonly Dictionary<string, BeanContext> _beans = new();

    public RoasterContext Roaster(string label) =>
        _roasters.TryGetValue(label, out var roaster)
            ? roaster
            : _roasters[label] = new RoasterContext(label);

    public BeanContext Bean(string name) =>
        _beans.TryGetValue(name, out var bean)
            ? bean
            : _beans[name] = new BeanContext(name);

    public void NewBean(string name, string? variety, string? process, string? origin) =>
        _beans[name] = new BeanContext(name, variety, process, origin);
}
