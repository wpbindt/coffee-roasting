using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Roasting;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Clock;
using CoffeeRoasting.Repository;
using CoffeeRoasting.Server.Messaging;
using CoffeeRoasting.Server.Tenancy;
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
        var dispatcher = new RequestDispatcher();

        services.AddHandler<AddRoast, AddRoastResponse, AddRoastHandler>(dispatcher);
        services.AddHandler<GetRoasts, GetRoastsResponse, GetRoastsHandler>(dispatcher);
        services.AddHandler<AddRoaster, AddRoasterResponse, AddRoasterHandler>(dispatcher);
        services.AddHandler<GetRoasters, GetRoastersResponse, GetRoastersHandler>(dispatcher);
        services.AddHandler<GetGuide, GetGuideResponse, GetGuideHandler>(dispatcher);
        services.AddHandler<GetBeans, GetBeansResponse, GetBeansHandler>(dispatcher);
        services.AddHandler<AddBean, AddBeanResponse, AddBeanHandler>(dispatcher);

        services.AddSingleton(dispatcher);
    }

    private static void AddHandler<TRequest, TResponse, THandler>(
        this IServiceCollection services, RequestDispatcher dispatcher)
        where THandler : class, IRequestHandler<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : IResponse
    {
        services.AddScoped<THandler>();
        dispatcher.Register<TRequest, TResponse, THandler>();
    }

    private static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped(provider =>
            CurrentRoaster.FromRequestHeader(provider.GetRequiredService<IHttpContextAccessor>()));

        switch (ExecutionEnvironment.Get())
        {
            case ExecutionEnvironmentValue.InMemory:
                services.AddInMemoryPersistence();
                break;
            case ExecutionEnvironmentValue.Local:
                services.AddSqlServerPersistence(configuration);
                break;
        }
    }

    private static void AddInMemoryPersistence(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryDatabase>();

        services.AddScoped(provider => new InMemoryUoW<Guid>(
            provider.GetRequiredService<InMemoryDatabase>(),
            provider.GetRequiredService<CurrentTenant<Guid>>().Tenant));
        services.AddScoped<IUnitOfWork<Guid>>(provider =>
            provider.GetRequiredService<InMemoryUoW<Guid>>());

        services.AddScoped<IRepository<Guid, Roaster>>(provider =>
            new InMemoryRepository<Guid, Roaster>(provider.GetRequiredService<InMemoryUoW<Guid>>()));
        services.AddScoped<IRepository<Guid, Roast>>(provider =>
            new InMemoryRepository<Guid, Roast>(provider.GetRequiredService<InMemoryUoW<Guid>>()));
        services.AddScoped<IRepository<Guid, Bean>>(provider =>
            new InMemoryRepository<Guid, Bean>(provider.GetRequiredService<InMemoryUoW<Guid>>()));
    }

    private static void AddSqlServerPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CoffeeRoastingDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("CoffeeRoasting")));

        services.AddScoped(provider => new EFUoWAdapter<Guid>(
            provider.GetRequiredService<CoffeeRoastingDbContext>(),
            provider.GetRequiredService<CurrentTenant<Guid>>().Tenant));
        services.AddScoped<IUnitOfWork<Guid>>(provider =>
            provider.GetRequiredService<EFUoWAdapter<Guid>>());

        services.AddScoped<IRepository<Guid, Roaster>>(provider =>
            new EFRepository<Guid, Guid, Roaster>(provider.GetRequiredService<EFUoWAdapter<Guid>>()));
        services.AddScoped<IRepository<Guid, Roast>>(provider =>
            new EFRepository<Guid, Guid, Roast>(provider.GetRequiredService<EFUoWAdapter<Guid>>()));
        services.AddScoped<IRepository<Guid, Bean>>(provider =>
            new EFRepository<Guid, Guid, Bean>(provider.GetRequiredService<EFUoWAdapter<Guid>>()));
    }
}
