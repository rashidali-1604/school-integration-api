using System;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Domain.Models
{
    public class Student
    {
        public Guid Id { get; set; }
        public string SchoolId { get; set; }
        public string ExternalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int YearLevel { get; set; }
        public StudentStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
