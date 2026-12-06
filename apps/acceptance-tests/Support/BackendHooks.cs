using CoffeeRoasting.Backend;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Clock;
using CoffeeRoasting.Server.Communication;
using CoffeeRoasting.Server.Communication.Http;
using CoffeeRoasting.Server.Communication.InProcess;
using CoffeeRoasting.Server.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

[Binding]
public sealed class BackendHooks(IObjectContainer container)
{
    private static AcceptanceTestTargetValue Target => AcceptanceTestTarget.Get();

    private static IServiceCommunicator<Guid>? _backend;
    private static IClockDriver? _clock;

    [BeforeTestRun]
    public static async Task CreateBackend()
    {
        if (Target == AcceptanceTestTargetValue.NoIo)
        {
            var services = new ServiceCollection();
            services.AddCoffeeRoasting(new ConfigurationBuilder().Build());
            var application = services.BuildServiceProvider();

            await ((IServiceProvider)application).RunMigrations();

            _backend = new InProcessServiceCommunicator<Guid>(
                application.GetRequiredService<IServiceScopeFactory>(),
                application.GetRequiredService<RequestDispatcher>());
            _clock = new InProcessClockDriver(application.GetRequiredService<TenantClockCollection<Guid>>());

            return;
        }

        var transport = new HttpClient { BaseAddress = new Uri(BackendUrl.Get()) };
        _backend = new HttpServiceCommunicator<Guid>(transport);
        _clock = new HttpClockDriver(transport);
    }

    [BeforeScenario]
    public void ProvideBackend()
    {
        if (_backend is null || _clock is null)
        {
            throw new InvalidOperationException($"No backend was created for target {Target}.");
        }

        container.RegisterInstanceAs(_backend);
        container.RegisterInstanceAs(_clock);
    }
}
