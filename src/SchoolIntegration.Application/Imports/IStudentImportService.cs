namespace SchoolIntegration.Application.Imports;

public interface IStudentImportService
{
    Task<StudentImportResult> ImportAsync(StudentImportRequest request, CancellationToken cancellationToken);
}
