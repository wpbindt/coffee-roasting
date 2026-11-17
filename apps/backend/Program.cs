using CoffeeRoasting.Backend;
using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Server;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCoffeeRoasting(builder.Configuration);

var app = builder.Build();

await app.Services.RunMigrations();

app.UseExceptionHandler();
app.UseCors();
app.MapOpenApi();

app.MapCommand<Guid, GetGuide, GetGuideResponse>();
app.MapCommand<Guid, AddRoaster, AddRoasterResponse>();
app.MapCommand<Guid, GetRoasters, GetRoastersResponse>();
app.MapCommand<Guid, AddRoast, AddRoastResponse>();
app.MapCommand<Guid, GetRoasts, GetRoastsResponse>();
app.MapClock();

app.Run();
