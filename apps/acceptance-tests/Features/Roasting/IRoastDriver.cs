using CoffeeRoasting.AcceptanceTests.Support;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

public interface IRoastDriver
{
    Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat);

    Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster);
}

public sealed record RoastDetails(TimeSpan Duration, int Heat, DateTimeOffset? RoastedAt);

public sealed class RoastRejected(string reason) : Exception(reason);
