using CoffeeRoasting.Server;

namespace CoffeeRoasting.Backend.Api;

public static class CommandEndpoints
{
    public static IEndpointRouteBuilder MapCommand<TRequest, TResponse>(this IEndpointRouteBuilder app)
        where TRequest : IRequest<TResponse>
        where TResponse : IResponse
    {
        app.MapPost($"/{typeof(TRequest).Name}", async (
                TRequest request,
                RequestDispatcher dispatcher,
                IServiceProvider scope,
                CancellationToken cancellationToken) =>
            {
                return await dispatcher.Dispatch(scope, request, cancellationToken);
            }
        ).WithName(typeof(TRequest).Name)
         .RequiresRoaster();

        return app;
    }
}
