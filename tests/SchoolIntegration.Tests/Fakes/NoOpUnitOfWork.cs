using SchoolIntegration.Application.Abstractions;

namespace SchoolIntegration.Tests.Fakes;

internal sealed class NoOpUnitOfWork : IUnitOfWork
{
    public int SaveCalls { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCalls++;
        return Task.FromResult(0);
    }
}
