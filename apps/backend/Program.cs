var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/guide", () => new Guide("https://www.kaffelogic.com/pages/home-roasting"));

app.Run();

internal sealed record Guide(string Url);

/// <summary>
/// Top-level statements compile to an internal Program, which
/// WebApplicationFactory&lt;Program&gt; cannot reach. This makes it public.
/// </summary>
public partial class Program;
