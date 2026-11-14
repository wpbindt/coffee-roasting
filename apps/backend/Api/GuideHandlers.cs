using CoffeeRoasting.Backend.RequestHandler;

namespace CoffeeRoasting.Backend.Api;

public sealed record GuideDTO(string Url);
public sealed record GetGuideResponse(GuideDTO Guide) : IResponse;
public sealed record GetGuide() : IRequest<GetGuideResponse>;

public sealed class GetGuideHandler() : IRequestHandler<GetGuide, GetGuideResponse>
{
    public async Task<GetGuideResponse> Handle(GetGuide request)
    {
            return new GetGuideResponse(new GuideDTO("https://www.kaffelogic.com/pages/home-roasting"));
    }
}
