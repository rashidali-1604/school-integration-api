using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SchoolIntegration.Api.ViewModels;
using SchoolIntegration.Application.Imports;
using SchoolIntegration.Application.Services;

namespace SchoolIntegration.Api.Controllers
{
    [ApiVersion("1")]
    [Route("api/v{version:apiVersion}/student-imports")]
    [ApiController]
    public class StudentImportsController : ControllerBase
    {
        private readonly StudentImportService _service;

        public StudentImportsController(StudentImportService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<StudentImportSummaryViewModel>> Import([FromBody] ImportStudentsRequestViewModel request)
        {
            var domainRequest = new StudentImportRequest
            {
                SchoolId = request.SchoolId,
                Students = request.Students.Select(x => new StudentImportItem
                {
                    ExternalId = x.ExternalId,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    YearLevel = x.YearLevel,
                    Status = x.Status
                }).ToList()
            };

            var import = await _service.ImportAsync(domainRequest).ConfigureAwait(false);

            return Ok(new StudentImportSummaryViewModel(import));
        }
    }
}
