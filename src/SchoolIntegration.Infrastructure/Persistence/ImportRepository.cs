using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Infrastructure.Persistence;

internal sealed class ImportRepository(AppDbContext db) : IImportRepository
{
    public Task AddAsync(Import import)
    {
        db.Imports.Add(import);
        return Task.CompletedTask;
    }
}
