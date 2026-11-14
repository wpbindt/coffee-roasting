namespace CoffeeRoasting.Clock;

public class SystemClock : IClock
{
    public async Task<DateTimeOffset> Now()
    {
        return DateTimeOffset.UtcNow;
    }
}
