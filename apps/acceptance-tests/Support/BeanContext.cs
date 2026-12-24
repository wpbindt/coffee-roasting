namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class BeanContext
{
    internal BeanContext(string name, string? variety = null, string? process = null, string? origin = null)
    {
        Name = name;
        Variety = variety;
        Process = process;
        Origin = origin;
    }

    public string Name { get; }

    public string? Variety { get; }

    public string? Process { get; }

    public string? Origin { get; }

    public Guid Id { get; internal set; }
}
