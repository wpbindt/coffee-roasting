using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public static class DatabaseSchema
{
    /// <summary>
    /// Prepares the schema. Runs before <c>app.Run()</c> binds the listener, so
    /// no request can reach a database that has not been prepared, and a failed
    /// migration is a failed boot rather than a server answering 500s.
    ///
    /// <para>
    /// The two databases have different lifetimes, so they are prepared
    /// differently. The in-memory one is built and discarded with the process,
    /// so it is created straight from the model; migrations there would record a
    /// history nobody ever reads. The real one persists, so it is migrated.
    /// </para>
    /// </summary>
    public static async Task RunMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<CoffeeRoastingDbContext>().Database;

        switch (ExecutionEnvironment.Get())
        {
            case ExecutionEnvironmentValue.InMemory:
                await database.EnsureCreatedAsync();
                break;
            case ExecutionEnvironmentValue.Local:
                await database.MigrateAsync();
                break;
        }
    }
}
