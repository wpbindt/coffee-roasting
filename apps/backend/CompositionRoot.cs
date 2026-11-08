using CoffeeRoasting.Backend.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend;

/// <summary>
/// Where the object graph is wired. The only place that knows which concrete
/// adapters sit behind the application's interfaces.
/// </summary>
public static class CompositionRoot
{
    public static IServiceCollection AddCoffeeRoasting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOpenApi();

        services.AddCors(options =>
            options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:4200")));

        services.AddPersistence(configuration);

        return services;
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

    }

    private static void AddInMemoryDatabase(this IServiceCollection services)
    {
        // An in-memory SQLite database lives only as long as a connection to it
        // is open, and every connection gets its own. One shared,
        // process-lifetime connection is what makes this a single database
        // rather than a new empty one per request.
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
