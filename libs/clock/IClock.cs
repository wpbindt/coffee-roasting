namespace CoffeeRoasting.Clock;

public interface IClock
{
    Task<DateTimeOffset> Now();
}
