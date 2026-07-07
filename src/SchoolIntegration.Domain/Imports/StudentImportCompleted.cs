namespace SchoolIntegration.Domain.Imports;

public sealed record StudentImportCompleted(
    Guid ImportId,
    string SchoolId,
    int Total,
    int Successful,
    int Failed,
    ImportStatus Status,
    DateTimeOffset CompletedAt);
