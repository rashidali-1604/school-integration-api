namespace SchoolIntegration.Application.Imports;

public sealed record StudentImportRequest(string SchoolId, IEnumerable<StudentImportItem> Students);
