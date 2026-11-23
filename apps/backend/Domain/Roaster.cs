using CoffeeRoasting.Repository;

namespace CoffeeRoasting.Backend.Domain;

public sealed class Roaster : HasId<Guid>
{
    public Roaster(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A roaster must have a name.", nameof(name));
        }

        Id = id;
        Name = name;
    }

    public Guid Id { get; }

    public string Name { get; private set; }
}
