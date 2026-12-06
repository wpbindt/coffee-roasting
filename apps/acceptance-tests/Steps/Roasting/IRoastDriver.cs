using CoffeeRoasting.AcceptanceTests.Support;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

public interface IRoastDriver
{
    Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat, string? beanName);

    Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster);
}

public sealed record RoastDetails(TimeSpan Duration, int Heat, DateTimeOffset? RoastedAt, string? BeanName);

public sealed class RoastRejected(string reason) : Exception(reason);
