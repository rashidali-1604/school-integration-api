using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Application.Abstractions;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetBySchoolAndExternalIdsAsync(string schoolId, IEnumerable<string> externalIds);

    Task AddAsync(Student student);
}
