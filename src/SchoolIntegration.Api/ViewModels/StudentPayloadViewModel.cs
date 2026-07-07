using System.ComponentModel.DataAnnotations;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Api.ViewModels
{
    public class StudentPayloadViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "ExternalId is required.")]
        public string ExternalId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "FirstName is required.")]
        public string FirstName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "LastName is required.")]
        public string LastName { get; set; }

        [Range(0, 13, ErrorMessage = "YearLevel must be between 0 and 13.")]
        public int YearLevel { get; set; }

        public StudentStatus Status { get; set; } = StudentStatus.Active;
    }
}
