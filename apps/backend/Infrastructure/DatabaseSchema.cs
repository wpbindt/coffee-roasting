using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public static class DatabaseSchema
{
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
