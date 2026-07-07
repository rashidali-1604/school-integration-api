using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Application.Imports;

public sealed record StudentImportResult(
    Guid ImportId,
    int Total,
    int Success,
    int Failed,
    ImportStatus Status);
