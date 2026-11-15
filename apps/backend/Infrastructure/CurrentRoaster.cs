namespace CoffeeRoasting.Backend.Infrastructure;

public interface ICurrentRoaster
{
    Guid Id { get; }
}

internal sealed class RoasterFromRequestHeader(IHttpContextAccessor context) : ICurrentRoaster
{
    public const string Header = "X-Roaster-Id";

    public Guid Id =>
        Guid.TryParse(context.HttpContext?.Request.Headers[Header], out var id) ? id : Guid.Empty;
}
