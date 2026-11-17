using CoffeeRoasting.Server;

namespace CoffeeRoasting.Backend.Infrastructure;

public static class CurrentRoaster
{
    public const string Header = "X-Roaster-Id";

    public static CurrentTenant<Guid> FromRequestHeader(IHttpContextAccessor context)
    {
        return new CurrentTenant<Guid>
        {
            Tenant = Guid.TryParse(context.HttpContext?.Request.Headers[Header], out var id) ? id : Guid.Empty,
        };
    }
}
