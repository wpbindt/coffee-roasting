using CoffeeRoasting.Backend;
using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Backend.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCoffeeRoasting(builder.Configuration);

var app = builder.Build();

await app.RunMigrations();

app.UseCors();
app.MapOpenApi();

app.MapGuides();
app.MapRoasters();

app.Run();

/// <summary>
/// Top-level statements compile to an internal Program, which
/// WebApplicationFactory&lt;Program&gt; cannot reach. This makes it public.
/// </summary>
public partial class Program;
