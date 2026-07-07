using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using SchoolIntegration.Application.Imports;
using SchoolIntegration.Domain.Imports;
using SchoolIntegration.Domain.Students;
using SchoolIntegration.Tests.Fakes;

namespace SchoolIntegration.Tests.Imports;

public class StudentImportServiceTests
{
    private readonly FakeStudentRepository _students = new();
    private readonly FakeImportRepository _imports = new();
    private readonly NoOpUnitOfWork _uow = new();
    private readonly RecordingEventPublisher _events = new();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 07, 07, 10, 0, 0, TimeSpan.Zero));

    private StudentImportService CreateService() => new(
        _students,
        _imports,
        _uow,
        _events,
        _clock,
        NullLogger<StudentImportService>.Instance);

    [Fact]
    public async Task Creates_new_students_when_none_exist()
    {
        var service = CreateService();
        var request = new StudentImportRequest("123", new[]
        {
            new StudentImportItem("S-1", "Ada", "Lovelace", 10, StudentStatus.Active),
            new StudentImportItem("S-2", "Alan", "Turing", 11, StudentStatus.Active),
        });

        var result = await service.ImportAsync(request, CancellationToken.None);

        result.Total.Should().Be(2);
        result.Success.Should().Be(2);
        result.Failed.Should().Be(0);
        result.Status.Should().Be(ImportStatus.Completed);
        _students.Store.Should().HaveCount(2);
    }

    [Fact]
    public async Task Updates_existing_students_matched_by_school_and_external_id()
    {
        var existing = Student.Create("123", "S-1", "Ada", "Lovelace", 10, StudentStatus.Active, _clock.UtcNow.AddDays(-1));
        _students.Store.Add(existing);

        var service = CreateService();
        var request = new StudentImportRequest("123", new[]
        {
            new StudentImportItem("S-1", "Ada", "Byron", 11, StudentStatus.Inactive)
        });

        var result = await service.ImportAsync(request, CancellationToken.None);

        result.Success.Should().Be(1);
        _students.Store.Should().ContainSingle();
        _students.Store[0].LastName.Should().Be("Byron");
        _students.Store[0].YearLevel.Should().Be(11);
        _students.Store[0].Status.Should().Be(StudentStatus.Inactive);
    }

    [Fact]
    public async Task Deduplicates_within_the_same_batch_keeping_last_occurrence()
    {
        var service = CreateService();
        var request = new StudentImportRequest("123", new[]
        {
            new StudentImportItem("S-1", "Ada", "Lovelace", 10, StudentStatus.Active),
            new StudentImportItem("S-1", "Ada", "Byron",    11, StudentStatus.Active)
        });

        var result = await service.ImportAsync(request, CancellationToken.None);

        result.Total.Should().Be(1);
        result.Success.Should().Be(1);
        _students.Store.Should().ContainSingle()
            .Which.LastName.Should().Be("Byron");
    }

    [Fact]
    public async Task Continues_on_per_record_failure_and_reports_counts()
    {
        var service = CreateService();
        var request = new StudentImportRequest("123", new[]
        {
            new StudentImportItem("S-1", "Ada",   "Lovelace", 10, StudentStatus.Active),
            new StudentImportItem("S-2", "",      "Turing",    9, StudentStatus.Active), // invalid: FirstName
            new StudentImportItem("S-3", "Grace", "Hopper",   12, StudentStatus.Active)
        });

        var result = await service.ImportAsync(request, CancellationToken.None);

        result.Total.Should().Be(3);
        result.Success.Should().Be(2);
        result.Failed.Should().Be(1);
        result.Status.Should().Be(ImportStatus.CompletedWithErrors);
        _students.Store.Select(s => s.ExternalId).Should().BeEquivalentTo(new[] { "S-1", "S-3" });
    }

    [Fact]
    public async Task Publishes_completion_event_with_final_counts()
    {
        var service = CreateService();
        var request = new StudentImportRequest("123", new[]
        {
            new StudentImportItem("S-1", "Ada", "Lovelace", 10, StudentStatus.Active)
        });

        var result = await service.ImportAsync(request, CancellationToken.None);

        _events.Published.Should().ContainSingle();
        var evt = _events.Published.Single().Should().BeOfType<StudentImportCompleted>().Subject;
        evt.ImportId.Should().Be(result.ImportId);
        evt.SchoolId.Should().Be("123");
        evt.Total.Should().Be(1);
        evt.Successful.Should().Be(1);
        evt.Failed.Should().Be(0);
        evt.Status.Should().Be(ImportStatus.Completed);
    }

    [Fact]
    public async Task Empty_payload_produces_empty_completed_import()
    {
        var service = CreateService();
        var request = new StudentImportRequest("123", Array.Empty<StudentImportItem>());

        var result = await service.ImportAsync(request, CancellationToken.None);

        result.Total.Should().Be(0);
        result.Success.Should().Be(0);
        result.Failed.Should().Be(0);
        result.Status.Should().Be(ImportStatus.Completed);
        _imports.Store.Should().ContainSingle();
    }

    [Fact]
    public async Task Rejects_request_with_missing_school_id()
    {
        var service = CreateService();
        var request = new StudentImportRequest("", Array.Empty<StudentImportItem>());

        var act = async () => await service.ImportAsync(request, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
