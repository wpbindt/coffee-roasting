using CoffeeRoasting.Repository;

namespace CoffeeRoasting.Roasting;

public sealed class Bean : HasId<Guid>, ITenantScoped<Guid>
{
    public Guid Id { get; }

    public string Name { get; }

    public Bean(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
