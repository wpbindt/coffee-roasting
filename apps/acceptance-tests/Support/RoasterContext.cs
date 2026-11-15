namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class RoasterContext
{
    internal RoasterContext(string label)
    {
        Label = label;
        Name = $"{label}-{Guid.NewGuid():N}";
    }

    public string Label { get; }

    public string Name { get; }

    public Guid Id { get; internal set; }
}
