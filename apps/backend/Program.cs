using CoffeeRoasting.Backend;
using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Backend.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCoffeeRoasting(builder.Configuration);

var app = builder.Build();

await app.RunMigrations();

app.UseExceptionHandler();
app.UseCors();
app.MapOpenApi();

app.MapGuides();
app.MapRoasters();
app.MapRoasts();
app.MapClock();

app.Run();
