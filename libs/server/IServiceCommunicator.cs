using Microsoft.Extensions.DependencyInjection;

namespace CoffeeRoasting.Server;

public interface IServiceCommunicator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse;
}

public sealed class InProcessServiceCommunicator(IServiceScopeFactory scopeFactory, RequestDispatcher dispatcher) : IServiceCommunicator
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse
    {
        using var scope = scopeFactory.CreateScope();

        return await dispatcher.Dispatch(scope, request, cancellationToken);
    }
}
