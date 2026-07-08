using System;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Application.IntegrationEvents
{
    public class StudentImportCompleted
    {
        public Guid ImportId { get; set; }
        public string SchoolId { get; set; }
        public int Total { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }
        public ImportStatus Status { get; set; }
        public DateTimeOffset CompletedAt { get; set; }
    }
}
