using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Infrastructure.Persistence;

internal sealed class ImportRepository : IImportRepository
{
    private readonly AppDbContext _db;

    public ImportRepository(AppDbContext db) => _db = db;

    public Task AddAsync(Import import, CancellationToken cancellationToken)
    {
        _db.Imports.Add(import);
        return Task.CompletedTask;
    }
}
