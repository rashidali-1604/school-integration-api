using Microsoft.AspNetCore.Mvc;
using SchoolIntegration.Api.Contracts;
using SchoolIntegration.Application.Imports;

namespace SchoolIntegration.Api.Controllers;

[ApiController]
[Route("student-imports")]
public sealed class StudentImportsController : ControllerBase
{
    private readonly IStudentImportService _service;

    public StudentImportsController(IStudentImportService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(ImportSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImportSummaryResponse>> Import(
        [FromBody] ImportStudentsRequest request,
        CancellationToken cancellationToken)
    {
        var domainRequest = new StudentImportRequest(
            request.SchoolId,
            request.Students
                .Select(s => new StudentImportItem(s.ExternalId, s.FirstName, s.LastName, s.YearLevel, s.Status))
                .ToList());

        var result = await _service.ImportAsync(domainRequest, cancellationToken);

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
