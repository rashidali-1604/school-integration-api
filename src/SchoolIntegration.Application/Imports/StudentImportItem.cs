using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Application.Imports;

public sealed record StudentImportItem(
    string ExternalId,
    string FirstName,
    string LastName,
    int YearLevel,
    StudentStatus Status);
