using Condo.BuildingBlocks.Application.Abstractions;

namespace Condo.BuildingBlocks.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
