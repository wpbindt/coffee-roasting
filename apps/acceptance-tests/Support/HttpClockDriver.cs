using System.Net.Http.Json;
using CoffeeRoasting.Server.Communication.Http;

namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class HttpClockDriver(HttpClient backend) : IClockDriver
{
    public async Task SetTime(RoasterContext roaster, DateTimeOffset time)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, "/fake/clock")
        {
            Content = JsonContent.Create(new { Time = time }),
        };
        request.Headers.Add(TenantHeader.Name, roaster.Id.ToString());

        var response = await backend.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}
