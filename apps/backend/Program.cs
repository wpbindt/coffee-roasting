using CoffeeRoasting.Backend.Api;
using CoffeeRoasting.Backend.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:4200")));

// --- driven adapter: persistence -------------------------------------------
// An in-memory SQLite database lives only as long as a connection to it is
// open, and every connection gets its own. One shared, process-lifetime
// connection is what makes this a single database rather than a new empty one
// per request.
builder.Services.AddSingleton(_ =>
{
    var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    return connection;
});

builder.Services.AddDbContext<CoffeeRoastingDbContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<SqliteConnection>()));

builder.Services.AddScoped<IRoasterData>(services =>
    services.GetRequiredService<CoffeeRoastingDbContext>());

var app = builder.Build();

// The database starts empty every run, so the schema has to be built.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<CoffeeRoastingDbContext>().Database.Migrate();
}

app.UseCors();
app.MapOpenApi();

// --- driving adapter: HTTP --------------------------------------------------
app.MapGuides();
app.MapRoasters();

app.Run();

/// <summary>
/// Top-level statements compile to an internal Program, which
/// WebApplicationFactory&lt;Program&gt; cannot reach. This makes it public.
/// </summary>
public partial class Program;
