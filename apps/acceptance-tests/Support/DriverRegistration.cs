using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

public static class DriverRegistration
{
    /// <summary>
    /// Binds a feature's driver interface to whichever implementation the
    /// current target calls for. Registered as a type rather than an instance
    /// so it is built lazily, after the hooks supplying its dependencies run.
    /// </summary>
    public static void RegisterDriverForTarget<TDriver, TUi, TBackend>(this IObjectContainer container)
        where TDriver : class
        where TUi : class, TDriver
        where TBackend : class, TDriver
    {
        switch (AcceptanceTestTargetResolver.Current)
        {
            case AcceptanceTestTarget.Ui:
                container.RegisterTypeAs<TUi, TDriver>();
                break;
            // Both backend targets use the same driver. They differ only in
            // the transport behind the API client, which BackendHooks decides.
            case AcceptanceTestTarget.Backend:
            case AcceptanceTestTarget.NoIo:
                container.RegisterTypeAs<TBackend, TDriver>();
                break;
        }
    }
}
