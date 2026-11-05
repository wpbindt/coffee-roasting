using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:4200")));

var app = builder.Build();
app.UseCors();
app.MapOpenApi();

var roasters = new ConcurrentBag<Roaster>();

app.MapGet("/guide", () => new Guide("https://www.kaffelogic.com/pages/home-roasting"))
   .WithName("GetGuide");

app.MapGet("/roasters", () => roasters.ToList())
   .WithName("GetRoasters");

app.MapPost("/roasters", (NewRoaster newRoaster) =>
{
    var roaster = new Roaster(newRoaster.Name);
    roasters.Add(roaster);
    // No Location: there is no GET /roasters/{name} to point at yet.
    return TypedResults.Created((string?)null, roaster);
})
.WithName("AddRoaster");

app.Run();

internal sealed record Guide(string Url);

internal sealed record Roaster(string Name);

internal sealed record NewRoaster(string Name);

/// <summary>
/// Top-level statements compile to an internal Program, which
/// WebApplicationFactory&lt;Program&gt; cannot reach. This makes it public.
/// </summary>
public partial class Program;
