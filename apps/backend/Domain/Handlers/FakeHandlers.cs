using CoffeeRoasting.Clock;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Backend.Domain.Handlers;

public sealed record SetClockResponse() : IResponse;
public sealed record SetClock(DateTimeOffset Time) : IRequest<SetClockResponse>;

public sealed class SetClockHandler(IClock clock) : IRequestHandler<SetClock, SetClockResponse>
{
    public async Task<SetClockResponse> Handle(SetClock request)
    {
            await ((FixeddClock) clock).SetTime(request.Time);
            return new SetClockResponse();
    }
}
