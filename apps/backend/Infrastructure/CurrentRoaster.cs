using CoffeeRoasting.Server.Communication.Http;
using CoffeeRoasting.Server.Tenancy;

namespace CoffeeRoasting.Backend.Infrastructure;

public static class CurrentRoaster
{
    public static CurrentTenant<Guid> FromRequestHeader(IHttpContextAccessor context)
    {
        return new CurrentTenant<Guid>
        {
            Tenant = Guid.TryParse(context.HttpContext?.Request.Headers[TenantHeader.Name], out var id) ? id : Guid.Empty,
        };
    }
}
