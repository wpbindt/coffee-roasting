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
    private Func<object, CancellationToken, Task<IResponse>>? handle;

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        where TResponse : IResponse
    {
        if (handle is null)
        {
            throw new UnknownRequest();
        }

        return (TResponse)await handle(request, cancellationToken);
    }

    public void Register<TRequest, TResponse, THandler>()
    where THandler : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResponse =>
        handle = async (object request, CancellationToken cancellationToken) =>
            (IResponse)await ((THandler)services.GetService(typeof(THandler))!)
                .Handle((TRequest)request, cancellationToken);
}
