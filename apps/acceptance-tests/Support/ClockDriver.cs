namespace CoffeeRoasting.AcceptanceTests.Support;

public interface IClockDriver
{
    Task SetTime(RoasterContext roaster, DateTimeOffset time);
}
