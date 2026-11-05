var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:4200")));

var app = builder.Build();
app.UseCors();
app.MapOpenApi();

app.MapGet("/guide", () => new Guide("https://www.kaffelogic.com/pages/home-roasting"))
   .WithName("GetGuide");

app.MapGet("/roasters", () => new List<int>())
   .WithName("GetRoasters");

app.Run();

internal sealed record Guide(string Url);

/// <summary>
/// Top-level statements compile to an internal Program, which
/// WebApplicationFactory&lt;Program&gt; cannot reach. This makes it public.
/// </summary>
public partial class Program;
