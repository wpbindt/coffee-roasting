using System.Collections.Immutable;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Roasting.Handlers;


public sealed record GetBeansResponse(ImmutableList<int> Beans) : IResponse;
public sealed record GetBeans() : IRequest<GetBeansResponse>;

public sealed class GetBeansHandler : IRequestHandler<GetBeans, GetBeansResponse>
{
  public async Task<GetBeansResponse> Handle(GetBeans request, CancellationToken cancellationToken)
  {
    return new GetBeansResponse([]);
  }
}
