using CoffeeRoasting.Repository;

namespace CoffeeRoasting.Roasting;

public sealed class Roast : HasId<Guid>, ITenantScoped<Guid>
{
    public const int MinimumHeat = 1;
    public const int MaximumHeat = 10;

    public Roast(Guid id, TimeSpan duration, int heat, DateTimeOffset roastedAt, Guid? beanId)
    {
        if (duration <= TimeSpan.Zero)
        {
            throw new ArgumentException("A roast must last longer than no time at all.", nameof(duration));
        }

        if (heat is < MinimumHeat or > MaximumHeat)
        {
            throw new ArgumentException(
                $"Heat must be between {MinimumHeat} and {MaximumHeat}.", nameof(heat));
        }

        Id = id;
        Duration = duration;
        Heat = heat;
        RoastedAt = roastedAt;
        BeanId = beanId;
    }

    public Guid Id { get; }

    public TimeSpan Duration { get; private set; }

    public int Heat { get; private set; }
    public DateTimeOffset RoastedAt { get; private set; }

    public Guid? BeanId { get; private set; }
}
