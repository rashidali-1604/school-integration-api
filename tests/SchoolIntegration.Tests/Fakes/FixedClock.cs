using SchoolIntegration.Application.Abstractions;

namespace SchoolIntegration.Tests.Fakes;

internal sealed class FixedClock : IClock
{
    public FixedClock(DateTimeOffset now) => UtcNow = now;
    public DateTimeOffset UtcNow { get; }
}
