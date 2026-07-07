using Microsoft.EntityFrameworkCore;
using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Infrastructure.Persistence;

internal sealed class StudentRepository(AppDbContext db) : IStudentRepository
{
    public async Task<IEnumerable<Student>> GetBySchoolAndExternalIdsAsync(string schoolId, IEnumerable<string> externalIds)
    {
        var ids = externalIds.ToList();
        if (ids.Count == 0)
        {
            return Enumerable.Empty<Student>();
        }

        return await db.Students
            .Where(s => s.SchoolId == schoolId && ids.Contains(s.ExternalId))
            .ToListAsync();
    }

    public Task AddAsync(Student student)
    {
        db.Students.Add(student);
        return Task.CompletedTask;
    }
}
