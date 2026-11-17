using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public static class DatabaseSchema
{
    public static async Task RunMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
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
