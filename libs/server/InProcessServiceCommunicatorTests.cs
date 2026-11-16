using Xunit;

namespace CoffeeRoasting.Server;

public class InProcessServiceCommunicatorTests
{
    [Fact]
    public async Task ItThrowsOnUnknownRequests()
    {
        var communicator = new InProcessServiceCommunicator();

        await Assert.ThrowsAsync<UnknownRequest>(() => communicator.Send(new Greet("Bob"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ItSendsARequestToItsHandler()
    {
        var communicator = new InProcessServiceCommunicator();
        communicator.Register<Greet, GreetResponse, GreetHandler>();

        var response = await communicator.Send(new Greet("Bob"), TestContext.Current.CancellationToken);

        Assert.Equal("Hello Bob", response.Greeting);
    }
}

public sealed record Greet(string Name) : IRequest<GreetResponse>;

public sealed record GreetResponse(string Greeting) : IResponse;

public sealed class GreetHandler : IRequestHandler<Greet, GreetResponse>
{
    public Task<GreetResponse> Handle(Greet request, CancellationToken cancellationToken) =>
        Task.FromResult(new GreetResponse($"Hello {request.Name}"));
}
