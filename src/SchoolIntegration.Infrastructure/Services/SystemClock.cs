using System;
using SchoolIntegration.Application.Interfaces;

namespace SchoolIntegration.Infrastructure.Services
{
    public class SystemClock : IClock
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
