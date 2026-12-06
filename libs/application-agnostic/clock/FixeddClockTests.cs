using Xunit;

namespace CoffeeRoasting.Clock;

public class FixeddClockTests
{
    [Fact]
    public async Task ItReturnsAFixedTime()
    {
        var clock = new FixeddClock();

        var returnedTime = await clock.Now();

        var expectedTime = new DateTimeOffset(new DateTime(new DateOnly(1999, 12, 14), new TimeOnly(12, 14, 31)));
        Assert.Equal(returnedTime, expectedTime);
    }

    [Fact]
    public async Task ItReturnsChangedTime()
    {
        var clock = new FixeddClock();

        var newTime = new DateTimeOffset(new DateTime(new DateOnly(1989, 12, 14), new TimeOnly(13, 14, 31)));
        await clock.SetTime(newTime);

        var returnedTime = await clock.Now();
        Assert.Equal(returnedTime, newTime);
    }
}
