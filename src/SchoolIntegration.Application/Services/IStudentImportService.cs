using System.Threading;
using System.Threading.Tasks;
using SchoolIntegration.Application.Imports;
using SchoolIntegration.Domain.Entities;

namespace SchoolIntegration.Application.Services
{
    public interface IStudentImportService
    {
        Task<Import> ImportAsync(StudentImportRequest request, CancellationToken cancellationToken);
    }
}
