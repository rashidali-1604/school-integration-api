using System;

namespace SchoolIntegration.Application.Interfaces
{
    public interface IClock
    {
        DateTimeOffset UtcNow { get; }
    }
}
