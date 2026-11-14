using Xunit;

namespace CoffeeRoasting.Clock;

public class TenantClockCollectionTests
{
    [Fact]
    public async Task ItReturnsAFixedClock()
    {
        var collection = new TenantClockCollection<int>();

        var tenantId = 1;
        var clock = collection.GetClock(tenantId);
        var returnedTime = await clock.Now();

        var expectedTime = new DateTimeOffset(new DateTime(new DateOnly(1999, 12, 14), new TimeOnly(12, 14, 31)));
        Assert.Equal(returnedTime, expectedTime);
    }

    [Fact]
    public async Task ItReturnsMovableClocks()
    {
        var collection = new TenantClockCollection<int>();

        var tenantId = 1;
        var clock = collection.GetClock(tenantId);
        var newTime = new DateTimeOffset(new DateTime(new DateOnly(1989, 12, 14), new TimeOnly(13, 14, 31)));
        await clock.SetTime(newTime);

        var sameClock = collection.GetClock(tenantId);

        var returnedTime = await sameClock.Now();
        Assert.Equal(returnedTime, newTime);
    }

    [Fact]
    public async Task ItGivesDifferentTenantsDifferentClocks()
    {
        var collection = new TenantClockCollection<int>();

        var tenantId = 1;
        var clock = collection.GetClock(tenantId);
        var newTime = new DateTimeOffset(new DateTime(new DateOnly(1989, 12, 14), new TimeOnly(13, 14, 31)));
        await clock.SetTime(newTime);

        var otherTenantId = 2;
        var otherClock = collection.GetClock(otherTenantId);

        var expectedTime = await new FixeddClock().Now();
        var returnedTime = await otherClock.Now();
        Assert.Equal(returnedTime, expectedTime);
    }
}
