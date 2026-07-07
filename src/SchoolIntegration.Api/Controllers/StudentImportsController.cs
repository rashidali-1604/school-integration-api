using Microsoft.AspNetCore.Mvc;
using SchoolIntegration.Api.Contracts;
using SchoolIntegration.Application.Imports;

namespace SchoolIntegration.Api.Controllers;

[ApiController]
[Route("student-imports")]
public sealed class StudentImportsController(IStudentImportService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ImportSummaryResponse>> Import([FromBody] ImportStudentsRequest request)
    {
        var domainRequest = new StudentImportRequest(
            request.SchoolId,
            request.Students.Select(s => new StudentImportItem(s.ExternalId, s.FirstName, s.LastName, s.YearLevel, s.Status)));

        var result = await service.ImportAsync(domainRequest);

        return Ok(new ImportSummaryResponse
        {
            ImportId = result.ImportId,
            Total = result.Total,
            Success = result.Success,
            Failed = result.Failed,
            Status = result.Status
        });
    }
}
