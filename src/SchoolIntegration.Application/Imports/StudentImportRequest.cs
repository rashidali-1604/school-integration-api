using System.Collections.Generic;

namespace SchoolIntegration.Application.Imports
{
    public class StudentImportRequest
    {
        public string SchoolId { get; set; }
        public IEnumerable<StudentImportItem> Students { get; set; }
    }
}
