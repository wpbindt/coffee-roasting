using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Clock;
using CoffeeRoasting.Server;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend;

public static class CompositionRoot
{
    public static IServiceCollection AddCoffeeRoasting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOpenApi(options =>
            options.AddSchemaTransformer((schema, context, _) =>
            {
                if (context.JsonTypeInfo.Type == typeof(TimeSpan))
                {
                    schema.Format = "duration";
                }

                return Task.CompletedTask;
            }));

        services.AddCors(options =>
            options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

        services.AddProblemDetails();
        services.AddExceptionHandler<InvalidRequestHandler>();

        services.AddPersistence(configuration);
        services.AddClock();
        services.AddHandlers();

        return services;
    }

    private static void AddClock(this IServiceCollection services)
    {
        services.AddSingleton<TenantClockCollection<Guid>>();

        services.AddScoped<IClock>(provider =>
            provider.GetRequiredService<TenantClockCollection<Guid>>()
                    .GetClock(provider.GetRequiredService<CurrentTenant<Guid>>().Tenant));
    }

    private static void AddHandlers(this IServiceCollection services)
    {
        services.AddScoped<AddRoastHandler>();
        services.AddScoped<GetRoastsHandler>();
        services.AddScoped<AddRoasterHandler>();
        services.AddScoped<GetRoastersHandler>();
        services.AddScoped<GetGuideHandler>();

        var dispatcher = new RequestDispatcher();
        dispatcher.Register<AddRoast, AddRoastResponse, AddRoastHandler>();
        dispatcher.Register<GetRoasts, GetRoastsResponse, GetRoastsHandler>();
        dispatcher.Register<AddRoaster, AddRoasterResponse, AddRoasterHandler>();
        dispatcher.Register<GetRoasters, GetRoastersResponse, GetRoastersHandler>();
        dispatcher.Register<GetGuide, GetGuideResponse, GetGuideHandler>();

        services.AddSingleton(dispatcher);
    }

    private static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        switch (ExecutionEnvironment.Get())
        {
            case ExecutionEnvironmentValue.InMemory:
                services.AddInMemoryDatabase();
                break;
            case ExecutionEnvironmentValue.Local:
                services.AddDbContext<CoffeeRoastingDbContext>(options =>
                    options.UseSqlServer(configuration.GetConnectionString("CoffeeRoasting")));
                break;
        }

        services.AddScoped<IRoasterData>(provider =>
            provider.GetRequiredService<CoffeeRoastingDbContext>());

        services.AddHttpContextAccessor();
        services.AddScoped(provider =>
            CurrentRoaster.FromRequestHeader(provider.GetRequiredService<IHttpContextAccessor>()));

        services.AddScoped<IRoastData>(provider =>
            provider.GetRequiredService<CoffeeRoastingDbContext>());
        services.AddScoped<IUnitOfWork>(provider => new EFUoWAdapter(provider.GetRequiredService<CoffeeRoastingDbContext>()));
    }

    private static void AddInMemoryDatabase(this IServiceCollection services)
    {
        services.AddSingleton(_ =>
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            return connection;
        });

        services.AddDbContext<CoffeeRoastingDbContext>((provider, options) =>
            options.UseSqlite(provider.GetRequiredService<SqliteConnection>()));
    }
}
