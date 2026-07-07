using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SchoolIntegration.Api.ViewModels
{
    public class ImportStudentsRequestViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "SchoolId is required.")]
        public string SchoolId { get; set; }

        public List<StudentPayloadViewModel> Students { get; set; } = new List<StudentPayloadViewModel>();
    }
}
