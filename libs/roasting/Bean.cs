using CoffeeRoasting.Repository;

namespace CoffeeRoasting.Roasting;

public sealed class Bean : HasId<Guid>, ITenantScoped<Guid>
{
    public Guid Id { get; }

    public string Name { get; }

    public string? Variety { get; }

    public string? Process { get; }

    public string? Origin { get; }

    public Bean(Guid id, string name, string? variety, string? process, string? origin)
    {
        Id = id;
        Name = name;
        Variety = variety;
        Process = process;
        Origin = origin;
    }
}
