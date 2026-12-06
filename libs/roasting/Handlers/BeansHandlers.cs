using System.Collections.Immutable;
using CoffeeRoasting.Repository;
using CoffeeRoasting.Server.Messaging;

namespace CoffeeRoasting.Roasting.Handlers;


public sealed record BeanDTO(Guid Id, string Name);
public sealed record GetBeansResponse(ImmutableList<BeanDTO> Beans) : IResponse;
public sealed record GetBeans() : IRequest<GetBeansResponse>;

public sealed class GetBeansHandler(
  IRepository<Guid, Bean> repository
) : IRequestHandler<GetBeans, GetBeansResponse>
{
  public async Task<GetBeansResponse> Handle(GetBeans request, CancellationToken cancellationToken)
  {
    var beans = await repository.All()!;
    return new GetBeansResponse(
      beans
        .Select(bean => new BeanDTO(bean.Id, bean.Name))
        .ToImmutableList()
    );
  }
}

public sealed record AddBeanResponse(Guid Id, string Name) : IResponse;
public sealed record AddBean(string BeanName) : IRequest<AddBeanResponse>;

public sealed class AddBeanHandler(
  IRepository<Guid, Bean> repository,
  IUnitOfWork<Guid> uow
) : IRequestHandler<AddBean, AddBeanResponse>
{
  public async Task<AddBeanResponse> Handle(AddBean request, CancellationToken cancellationToken)
  {
    var bean = new Bean(Guid.NewGuid(), request.BeanName);
    repository.Add(bean);
    await uow.Commit(cancellationToken);
    return new AddBeanResponse(bean.Id, bean.Name);
  }
}
