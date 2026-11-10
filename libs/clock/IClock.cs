public interface IClock
{
    Task<DateTimeOffset> Now();
}
