using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Application.Abstractions;

public interface IStudentRepository
{
    Task<IReadOnlyDictionary<string, Student>> GetBySchoolAndExternalIdsAsync(
        string schoolId,
        IReadOnlyCollection<string> externalIds,
        CancellationToken cancellationToken);

    Task AddAsync(Student student, CancellationToken cancellationToken);
}
