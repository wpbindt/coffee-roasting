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

public class FixeddClock : IClock
{
    private DateTimeOffset time;

    public FixeddClock()
    {
        time = new DateTimeOffset(new DateTime(new DateOnly(1999,12,14), new TimeOnly(12, 14, 31)));
    }

    public async Task<DateTimeOffset> Now()
    {
        return time;
    }

    public async Task SetTime(DateTimeOffset newTime)
    {
        time = newTime;
    }
}
