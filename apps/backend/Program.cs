using CoffeeRoasting.Backend;
using CoffeeRoasting.Backend.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCoffeeRoasting();

var app = builder.Build();
app.CreateDatabaseSchema();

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
