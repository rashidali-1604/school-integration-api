using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Tests.Fakes;

internal sealed class FakeStudentRepository : IStudentRepository
{
    public List<Student> Store { get; } = new();

    public Task AddAsync(Student student)
    {
        Store.Add(student);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Student>> GetBySchoolAndExternalIdsAsync(string schoolId, IEnumerable<string> externalIds)
    {
        var ids = externalIds.ToHashSet(StringComparer.Ordinal);
        var found = Store.Where(s => s.SchoolId == schoolId && ids.Contains(s.ExternalId));
        return Task.FromResult(found);
    }
}
