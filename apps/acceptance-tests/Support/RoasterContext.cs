namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Everything a scenario knows about one roaster.
///
/// <para>
/// <see cref="Label"/> is what the feature file calls it — "Bob". <see cref="Name"/>
/// is what the application sees, made unique to this scenario so that two
/// scenarios both talking about "Bob" never touch the same tenant.
/// </para>
/// </summary>
public sealed class RoasterContext
{
    internal RoasterContext(string label)
    {
        Label = label;
        Name = $"{label}-{Guid.NewGuid():N}";
    }

    public string Label { get; }

    public string Name { get; }
}
