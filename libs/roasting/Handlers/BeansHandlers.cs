using System.Collections.Immutable;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Roasting.Handlers;


public sealed record GetBeansResponse(ImmutableList<string> Beans) : IResponse;
public sealed record GetBeans() : IRequest<GetBeansResponse>;

public sealed class GetBeansHandler : IRequestHandler<GetBeans, GetBeansResponse>
{
  public async Task<GetBeansResponse> Handle(GetBeans request, CancellationToken cancellationToken)
  {
    return new GetBeansResponse([]);
  }
}

public sealed record AddBeanResponse() : IResponse;
public sealed record AddBean(string BeanName) : IRequest<AddBeanResponse>;

public sealed class AddBeanHandler : IRequestHandler<AddBean, AddBeanResponse>
{
  public async Task<AddBeanResponse> Handle(AddBean request, CancellationToken cancellationToken)
  {
    return new AddBeanResponse();
  }
}
