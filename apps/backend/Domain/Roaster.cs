namespace CoffeeRoasting.Backend.Domain;

/// <summary>
/// A tenant of the application. Knows nothing about how it is stored.
/// </summary>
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

    /// <summary>Assigned by the store on first commit.</summary>
    public int Id { get; private set; }

    public string Name { get; private set; }
}
