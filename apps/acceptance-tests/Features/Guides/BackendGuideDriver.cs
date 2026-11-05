namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>
/// Reaches the guides through the backend, without a browser. There is no
/// backend yet, so every step is unimplemented.
/// </summary>
public sealed class BackendGuideDriver : IGuideDriver
{
    public Task OpenHomepage() => throw NotImplemented(nameof(OpenHomepage));

    public Task<int> CountGuidesToCoffeeRoasting() =>
        throw NotImplemented(nameof(CountGuidesToCoffeeRoasting));

    private static NotImplementedException NotImplemented(string step) =>
        new($"{nameof(BackendGuideDriver)}.{step} is not implemented yet: there is no backend to drive.");
}
