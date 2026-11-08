using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

public static class DriverRegistration
{
    public static void RegisterDriverForTarget<TDriver, TUi, TBackend>(this IObjectContainer container)
        where TDriver : class
        where TUi : class, TDriver
        where TBackend : class, TDriver
    {
        switch (AcceptanceTestTarget.Get())
        {
            case AcceptanceTestTargetValue.Ui:
                container.RegisterTypeAs<TUi, TDriver>();
                break;
            case AcceptanceTestTargetValue.Backend:
            case AcceptanceTestTargetValue.NoIo:
                container.RegisterTypeAs<TBackend, TDriver>();
                break;
        }
    }
}
