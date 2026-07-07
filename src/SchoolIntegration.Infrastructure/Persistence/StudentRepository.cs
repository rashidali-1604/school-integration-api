using Microsoft.EntityFrameworkCore;
using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Infrastructure.Persistence;

internal sealed class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;

    public StudentRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyDictionary<string, Student>> GetBySchoolAndExternalIdsAsync(
        string schoolId,
        IReadOnlyCollection<string> externalIds,
        CancellationToken cancellationToken)
    {
        if (externalIds.Count == 0)
        {
            return new Dictionary<string, Student>(StringComparer.Ordinal);
        }

        var students = await _db.Students
            .Where(s => s.SchoolId == schoolId && externalIds.Contains(s.ExternalId))
            .ToListAsync(cancellationToken);

        return students.ToDictionary(s => s.ExternalId, StringComparer.Ordinal);
    }

    public Task AddAsync(Student student, CancellationToken cancellationToken)
    {
        _db.Students.Add(student);
        return Task.CompletedTask;
    }
}
