using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Imports;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Application.Imports;

public sealed class StudentImportService(
    IStudentRepository students,
    IImportRepository imports,
    IUnitOfWork uow,
    IEventPublisher events,
    IClock clock,
    ILogger<StudentImportService> logger) : IStudentImportService
{
    public async Task<StudentImportResult> ImportAsync(StudentImportRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.SchoolId))
        {
            throw new ArgumentException("SchoolId is required.", nameof(request));
        }

        var receivedAt = clock.UtcNow;
        var incoming = request.Students ?? Enumerable.Empty<StudentImportItem>();

        var deduped = incoming
            .Where(s => !string.IsNullOrWhiteSpace(s.ExternalId))
            .GroupBy(s => s.ExternalId, StringComparer.Ordinal)
            .Select(g => g.Last())
            .ToList();

        var import = Import.Start(request.SchoolId, deduped.Count, receivedAt);
        await imports.AddAsync(import);

        var existing = deduped.Count == 0
            ? new Dictionary<string, Student>(StringComparer.Ordinal)
            : (await students.GetBySchoolAndExternalIdsAsync(request.SchoolId, deduped.Select(s => s.ExternalId)))
                .ToDictionary(s => s.ExternalId, StringComparer.Ordinal);

        var success = 0;
        var failed = 0;

        foreach (var item in deduped)
        {
            try
            {
                Validate(item);

                if (existing.TryGetValue(item.ExternalId, out var current))
                {
                    current.UpdateFrom(item.FirstName, item.LastName, item.YearLevel, item.Status, receivedAt);
                }
                else
                {
                    var student = Student.Create(
                        request.SchoolId,
                        item.ExternalId,
                        item.FirstName,
                        item.LastName,
                        item.YearLevel,
                        item.Status,
                        receivedAt);
                    await students.AddAsync(student);
                }

                success++;
            }
            catch (Exception ex)
            {
                failed++;
                logger.LogWarning(ex,
                    "Failed to import student ExternalId={ExternalId} in ImportId={ImportId}",
                    item.ExternalId, import.Id);
            }
        }

        import.Complete(success, failed);
        await uow.SaveChangesAsync();

        var completedEvent = new StudentImportCompleted(
            import.Id,
            import.SchoolId,
            import.TotalRecords,
            import.SuccessfulRecords,
            import.FailedRecords,
            import.Status,
            clock.UtcNow);

        await events.PublishAsync(completedEvent);

        logger.LogInformation(
            "Import {ImportId} completed for school {SchoolId}: total={Total} success={Success} failed={Failed} status={Status}",
            import.Id, import.SchoolId, import.TotalRecords, import.SuccessfulRecords, import.FailedRecords, import.Status);

        return new StudentImportResult(import.Id, import.TotalRecords, success, failed, import.Status);
    }

    private static void Validate(StudentImportItem item)
    {
        if (string.IsNullOrWhiteSpace(item.FirstName))
        {
            throw new ArgumentException("FirstName is required.");
        }

        if (string.IsNullOrWhiteSpace(item.LastName))
        {
            throw new ArgumentException("LastName is required.");
        }

        if (item.YearLevel is < 0 or > 13)
        {
            throw new ArgumentOutOfRangeException(nameof(item.YearLevel), item.YearLevel, "YearLevel must be 0..13.");
        }
    }
}
