namespace CoffeeRoasting.Backend.Infrastructure;

public interface ICurrentRoaster
{
    int Id { get; }
}

internal sealed class RoasterFromRequestHeader(IHttpContextAccessor context) : ICurrentRoaster
{
    public const string Header = "X-Roaster-Id";

    public int Id =>
        int.TryParse(context.HttpContext?.Request.Headers[Header], out var id) ? id : 0;
}
