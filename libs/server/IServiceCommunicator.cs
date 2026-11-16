namespace CoffeeRoasting.Server;

public sealed class UnknownRequest()
    : Exception("Unknown request");

public interface IServiceCommunicator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse;
}

public sealed class InProcessServiceCommunicator(IServiceProvider services) : IServiceCommunicator
{
    private readonly Dictionary<Type, Func<object, CancellationToken, Task<IResponse>>> handlers = [];

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse
    {
        if (!handlers.TryGetValue(request.GetType(), out var handle))
        {
            throw new UnknownRequest();
        }

        return (TResponse)await handle(request, cancellationToken);
    }

    public void Register<TRequest, TResponse, THandler>()
    where THandler : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResponse
    {
        handlers[typeof(TRequest)] = async (object request, CancellationToken cancellationToken) =>
        {
            var handler = (THandler)services.GetService(typeof(THandler))!;
            return (IResponse)await handler.Handle((TRequest)request, cancellationToken);
        };
    }
}
