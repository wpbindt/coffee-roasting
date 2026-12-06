using CoffeeRoasting.Server.Messaging;
using CoffeeRoasting.Server.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeRoasting.Server.Communication.InProcess;

public sealed class InProcessServiceCommunicator<TTenant>(
    IServiceScopeFactory scopeFactory,
    RequestDispatcher dispatcher) : IServiceCommunicator<TTenant>
    where TTenant : notnull
{
    public async Task<TResponse> Send<TResponse>(TTenant tenant, IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse
    {
        using var scope = scopeFactory.CreateScope();
        scope.ServiceProvider.GetRequiredService<CurrentTenant<TTenant>>().Tenant = tenant;

        try
        {
            return await dispatcher.Dispatch(scope.ServiceProvider, request, cancellationToken);
        }
        catch (ArgumentException invalid)
        {
            throw new RequestRejected(invalid.Message);
        }
    }
}
