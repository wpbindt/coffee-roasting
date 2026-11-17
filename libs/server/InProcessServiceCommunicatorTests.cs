using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CoffeeRoasting.Server;

public class InProcessServiceCommunicatorTests
{
    [Fact]
    public async Task ItThrowsOnUnknownRequests()
    {
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );

        await Assert.ThrowsAsync<UnknownRequest>(() => communicator.Send(1, new Greet("Bob"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ItSendsARequestToItsHandler()
    {
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .AddScoped<GreetHandler>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );
        dispatcher.Register<Greet, GreetResponse, GreetHandler>();

        var response = await communicator.Send(1, new Greet("Bob"), TestContext.Current.CancellationToken);

        Assert.Equal("Hello Bob", response.Greeting);
    }

    [Fact]
    public async Task ItSendsEachRequestToItsOwnHandler()
    {
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .AddScoped<GreetHandler>()
            .AddScoped<SalutationHandler>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );
        dispatcher.Register<Greet, GreetResponse, GreetHandler>();
        dispatcher.Register<Salute, SaluteResponse, SalutationHandler>();

        var greeting = await communicator.Send(1, new Greet("Bob"), TestContext.Current.CancellationToken);
        var salutation = await communicator.Send(1, new Salute("Bob"), TestContext.Current.CancellationToken);

        Assert.Equal("Hello Bob", greeting.Greeting);
        Assert.Equal("Greetings Bob", salutation.Salutation);
    }

    [Fact]
    public async Task ItInjectsTheHandlerDependencies()
    {
        var expected = "expectedString";
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .AddSingleton(new Dependency(expected))
            .AddScoped<DependencyIsInjectedHandler>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );

        dispatcher.Register<DependencyIsInjectedCommand, DependencyIsInjectedResponse, DependencyIsInjectedHandler>();

        var response = await communicator.Send(1, new DependencyIsInjectedCommand(), TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.expected);
    }

    [Fact]
    public async Task ItInjectsRequestScopedDependencies()
    {
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .AddScoped<ScopedDependency>()
            .AddScoped<ScopedDependencyHandler>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );

        dispatcher.Register<ScopedDependencyCommand, ScopedDependencyResponse, ScopedDependencyHandler>();

        var first = await communicator.Send(1, new ScopedDependencyCommand(), TestContext.Current.CancellationToken);
        var second = await communicator.Send(1, new ScopedDependencyCommand(), TestContext.Current.CancellationToken);

        Assert.NotSame(first.Dependency, second.Dependency);
    }

    [Fact]
    public async Task ItUsesTheServicesOfTheTenantItSendsFor()
    {
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .AddScoped(provider => provider.GetRequiredService<CurrentTenant<int>>().Tenant == 1
                ? new Dependency("one")
                : new Dependency("two"))
            .AddScoped<DependencyIsInjectedHandler>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );

        dispatcher.Register<DependencyIsInjectedCommand, DependencyIsInjectedResponse, DependencyIsInjectedHandler>();

        var one = await communicator.Send(1, new DependencyIsInjectedCommand(), TestContext.Current.CancellationToken);
        var two = await communicator.Send(2, new DependencyIsInjectedCommand(), TestContext.Current.CancellationToken);

        Assert.Equal("one", one.expected);
        Assert.Equal("two", two.expected);
    }

    [Fact]
    public async Task ItTranslatesInvalidRequestsIntoRejections()
    {
        var services = new ServiceCollection()
            .AddScoped<CurrentTenant<int>>()
            .AddScoped<RefusingHandler>()
            .BuildServiceProvider();
        var dispatcher = new RequestDispatcher();
        var communicator = new InProcessServiceCommunicator<int>(
            (IServiceScopeFactory)services.GetService(typeof(IServiceScopeFactory))!, 
            dispatcher
        );

        dispatcher.Register<Refuse, RefuseResponse, RefusingHandler>();

        var rejection = await Assert.ThrowsAsync<RequestRejected>(
            () => communicator.Send(1, new Refuse(), TestContext.Current.CancellationToken));

        Assert.Equal("not allowed", rejection.Message);
    }
}

public sealed record Greet(string Name) : IRequest<GreetResponse>;

public sealed record GreetResponse(string Greeting) : IResponse;

public sealed class GreetHandler : IRequestHandler<Greet, GreetResponse>
{
    public Task<GreetResponse> Handle(Greet request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GreetResponse($"Hello {request.Name}"));
    }
}

public sealed record Salute(string Name) : IRequest<SaluteResponse>;

public sealed record SaluteResponse(string Salutation) : IResponse;

public sealed class SalutationHandler : IRequestHandler<Salute, SaluteResponse>
{
    public Task<SaluteResponse> Handle(Salute request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new SaluteResponse($"Greetings {request.Name}"));
    }
}

public sealed record DependencyIsInjectedCommand() : IRequest<DependencyIsInjectedResponse>;
public sealed record DependencyIsInjectedResponse(string expected) : IResponse;

public sealed record Dependency(string expected);

public sealed class DependencyIsInjectedHandler(Dependency dependency) : IRequestHandler<DependencyIsInjectedCommand, DependencyIsInjectedResponse>
{
    public async Task<DependencyIsInjectedResponse> Handle(DependencyIsInjectedCommand request, CancellationToken cancellationToken)
    {
        return new DependencyIsInjectedResponse(dependency.expected);
    }
}

public sealed record ScopedDependencyCommand() : IRequest<ScopedDependencyResponse>;
public sealed record ScopedDependencyResponse(ScopedDependency Dependency) : IResponse;

public sealed class ScopedDependency
{
}

public sealed class ScopedDependencyHandler(ScopedDependency dependency) : IRequestHandler<ScopedDependencyCommand, ScopedDependencyResponse>
{
    public Task<ScopedDependencyResponse> Handle(ScopedDependencyCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ScopedDependencyResponse(dependency));
    }
}

public sealed record Refuse() : IRequest<RefuseResponse>;
public sealed record RefuseResponse() : IResponse;

public sealed class RefusingHandler : IRequestHandler<Refuse, RefuseResponse>
{
    public Task<RefuseResponse> Handle(Refuse request, CancellationToken cancellationToken)
    {
        throw new ArgumentException("not allowed");
    }
}
