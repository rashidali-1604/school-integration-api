using SchoolIntegration.Application.Abstractions;

namespace SchoolIntegration.Infrastructure;

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
