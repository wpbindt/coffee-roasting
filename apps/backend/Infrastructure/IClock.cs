public interface IClock
{
    Task<DateTimeOffset> Now();
}

public class SystemClock : IClock
{
    public async Task<DateTimeOffset> Now()
    {
        return DateTimeOffset.UtcNow;
    }

}

public class FixeddClock(DateTimeOffset time) : IClock
{
    public async Task<DateTimeOffset> Now()
    {
        return time;
    }

    public async Task SetTime(DateTimeOffset newTime)
    {
        time = newTime;
    }
}
