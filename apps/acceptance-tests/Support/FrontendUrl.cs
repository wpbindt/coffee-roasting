namespace CoffeeRoasting.AcceptanceTests.Support;

public static class FrontendUrl
{
    public static string Get() =>
        Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";
}
