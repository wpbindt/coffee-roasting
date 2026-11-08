namespace CoffeeRoasting.Backend.Domain;

public sealed class Roaster
{
    public Roaster(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A roaster must have a name.", nameof(name));
        }

        Name = name;
    }

    public int Id { get; private set; }

    public string Name { get; private set; }
}
