using System;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Domain.Models
{
    public class Import
    {
        public Guid Id { get; set; }
        public string SchoolId { get; set; }
        public DateTimeOffset ReceivedAt { get; set; }
        public int TotalRecords { get; set; }
        public int SuccessfulRecords { get; set; }
        public int FailedRecords { get; set; }
        public ImportStatus Status { get; set; }
    }
}
