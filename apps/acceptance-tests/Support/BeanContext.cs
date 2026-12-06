namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class BeanContext
{
    internal BeanContext(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public Guid Id { get; internal set; }
}
