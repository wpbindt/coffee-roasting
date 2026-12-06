using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Server.Communication.Http;

namespace CoffeeRoasting.Backend.App;

public sealed class CoffeeRoastingApp
{
    WebApplication? app;
    public async Task Initialize(string [] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddCoffeeRoasting(builder.Configuration);

        app = builder.Build();

        await app.Services.RunMigrations();

        app.UseExceptionHandler();
        app.UseCors();
        app.MapOpenApi();

        app.MapCommand<Guid, GetGuide, GetGuideResponse>();
        app.MapCommand<Guid, AddRoaster, AddRoasterResponse>();
        app.MapCommand<Guid, GetRoasters, GetRoastersResponse>();
        app.MapCommand<Guid, AddRoast, AddRoastResponse>();
        app.MapCommand<Guid, GetRoasts, GetRoastsResponse>();
        app.MapCommand<Guid, AddBean, AddBeanResponse>();
        app.MapCommand<Guid, GetBeans, GetBeansResponse>();
        app.MapClock();
    }

    public void Serve()
    {
        if (app is null) throw new Exception();

        app.Run();
    }
}