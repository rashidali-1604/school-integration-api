namespace SchoolIntegration.Application.Imports;

public sealed record StudentImportRequest(
    string SchoolId,
    IReadOnlyList<StudentImportItem> Students);
