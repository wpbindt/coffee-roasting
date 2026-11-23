using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Infrastructure;

public static class DatabaseSchema
{
    public static async Task RunMigrations(this IServiceProvider services)
    {
        if (ExecutionEnvironment.Get() == ExecutionEnvironmentValue.InMemory) return;

        using var scope = services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<CoffeeRoastingDbContext>().Database.MigrateAsync();
    }
}
