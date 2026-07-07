using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Application.Imports
{
    public class StudentImportItem
    {
        public string ExternalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int YearLevel { get; set; }
        public StudentStatus Status { get; set; }
    }
}
