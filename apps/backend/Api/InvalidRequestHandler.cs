using Microsoft.AspNetCore.Diagnostics;

namespace CoffeeRoasting.Backend.Api;

internal sealed class InvalidRequestHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ArgumentException invalid)
        {
            return false;
        }

        await Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [invalid.ParamName ?? "request"] = [invalid.Message],
        }).ExecuteAsync(context);

        return true;
    }
}
