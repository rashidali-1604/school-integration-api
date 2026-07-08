using System;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Domain.Entities
{
    public class Student
    {
        private Student()
        {
        }

        public Guid Id { get; private set; }
        public string SchoolId { get; private set; }
        public string ExternalId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public int YearLevel { get; private set; }
        public StudentStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }

        public static Student Create(
            string schoolId,
            string externalId,
            string firstName,
            string lastName,
            int yearLevel,
            StudentStatus status,
            DateTimeOffset now)
        {
            return new Student
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolId,
                ExternalId = externalId,
                FirstName = firstName,
                LastName = lastName,
                YearLevel = yearLevel,
                Status = status,
                CreatedAt = now,
                UpdatedAt = now
            };
        }

        public void UpdateDetails(
            string firstName,
            string lastName,
            int yearLevel,
            StudentStatus status,
            DateTimeOffset now)
        {
            FirstName = firstName;
            LastName = lastName;
            YearLevel = yearLevel;
            Status = status;
            UpdatedAt = now;
        }
    }
}
