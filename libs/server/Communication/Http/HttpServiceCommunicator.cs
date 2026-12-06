using System.Net;
using System.Net.Http.Json;
using CoffeeRoasting.Server.Messaging;

namespace CoffeeRoasting.Server.Communication.Http;

public sealed class HttpServiceCommunicator<TTenant>(HttpClient backend) : IServiceCommunicator<TTenant>
    where TTenant : notnull
{
    public async Task<TResponse> Send<TResponse>(TTenant tenant, IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, $"/{request.GetType().Name}")
        {
            Content = JsonContent.Create(request, request.GetType()),
        };
        message.Headers.Add(TenantHeader.Name, tenant.ToString());

        var response = await backend.SendAsync(message, cancellationToken);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new RequestRejected(await response.Content.ReadAsStringAsync(cancellationToken));
        }

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken))!;
    }
}
