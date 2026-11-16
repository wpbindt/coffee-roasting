namespace CoffeeRoasting.Server;

public interface IServiceCommunicator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request) where TResponse : IResponse;
}

public sealed class InProcessServiceCommunicator : IServiceCommunicator
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request) where TResponse : IResponse
    {
        throw new NotImplementedException();
    }

    public void Register<TRequest, TResponse, THandler>()
    where THandler : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResponse
    {
        throw new NotImplementedException();
    }
}
