using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Application.Abstractions;

public interface IImportRepository
{
    Task AddAsync(Import import, CancellationToken cancellationToken);
}
