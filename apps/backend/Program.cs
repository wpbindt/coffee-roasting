using CoffeeRoasting.Backend;
using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Backend.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCoffeeRoasting(builder.Configuration);

var app = builder.Build();

await app.RunMigrations();

app.UseExceptionHandler();
app.UseCors();
app.MapOpenApi();

app.MapCommand<GetGuide, GetGuideResponse>();
app.MapCommand<AddRoaster, AddRoasterResponse>();
app.MapCommand<GetRoasters, GetRoastersResponse>();
app.MapCommand<AddRoast, AddRoastResponse>();
app.MapCommand<GetRoasts, GetRoastsResponse>();
app.MapClock();

app.Run();
