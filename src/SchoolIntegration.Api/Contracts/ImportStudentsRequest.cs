using System.ComponentModel.DataAnnotations;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Api.Contracts;

public sealed class ImportStudentsRequest
{
    [Required]
    public string SchoolId { get; set; } = default!;

    [Required]
    public List<StudentPayload> Students { get; set; } = new();
}

public sealed class StudentPayload
{
    [Required]
    public string ExternalId { get; set; } = default!;

    [Required]
    public string FirstName { get; set; } = default!;

    [Required]
    public string LastName { get; set; } = default!;

    [Range(0, 13)]
    public int YearLevel { get; set; }

    public StudentStatus Status { get; set; } = StudentStatus.Active;
}
