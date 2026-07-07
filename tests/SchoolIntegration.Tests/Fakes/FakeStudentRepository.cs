using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Tests.Fakes;

internal sealed class FakeStudentRepository : IStudentRepository
{
    public List<Student> Store { get; } = new();

    public Task AddAsync(Student student, CancellationToken cancellationToken)
    {
        Store.Add(student);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyDictionary<string, Student>> GetBySchoolAndExternalIdsAsync(
        string schoolId,
        IReadOnlyCollection<string> externalIds,
        CancellationToken cancellationToken)
    {
        var dict = Store
            .Where(s => s.SchoolId == schoolId && externalIds.Contains(s.ExternalId))
            .ToDictionary(s => s.ExternalId, StringComparer.Ordinal);

        return Task.FromResult<IReadOnlyDictionary<string, Student>>(dict);
    }
}
