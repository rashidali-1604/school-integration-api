using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Tests.Fakes;

internal sealed class FakeImportRepository : IImportRepository
{
    public List<Import> Store { get; } = new();

    public Task AddAsync(Import import)
    {
        Store.Add(import);
        return Task.CompletedTask;
    }
}
