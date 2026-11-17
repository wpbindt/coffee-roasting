using CoffeeRoasting.Clock;

namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class InProcessClockDriver(TenantClockCollection<Guid> clocks) : IClockDriver
{
    public async Task SetTime(RoasterContext roaster, DateTimeOffset time) =>
        await clocks.GetClock(roaster.Id).SetTime(time);
}
