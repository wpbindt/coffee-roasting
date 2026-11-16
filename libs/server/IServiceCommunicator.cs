namespace CoffeeRoasting.Server;

public sealed class UnknownRequest()
    : Exception("Unknown request");

public interface IServiceCommunicator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request) where TResponse : IResponse;
}

public sealed class InProcessServiceCommunicator : IServiceCommunicator
{
    private Func<object, Task<IResponse>>? handle;

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request) where TResponse : IResponse
    {
        if (handle is null)
        {
            throw new UnknownRequest();
        }

        return (TResponse)await handle(request);
    }

    public void Register<TRequest, TResponse, THandler>()
    where THandler : IRequestHandler<TRequest, TResponse>, new()
    where TRequest : IRequest<TResponse>
    where TResponse : IResponse =>
        handle = async (object request) =>
            (IResponse)await new THandler().Handle((TRequest)request, CancellationToken.None);
}
