var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/guide", () => new Guide("https://www.kaffelogic.com/pages/home-roasting"));

app.Run();

internal sealed record Guide(string Url);
