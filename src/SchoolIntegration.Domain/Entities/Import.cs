using System;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Domain.Entities
{
    public class Import
    {
        private Import()
        {
        }

        public Guid Id { get; private set; }
        public string SchoolId { get; private set; }
        public DateTimeOffset ReceivedAt { get; private set; }
        public int TotalRecords { get; private set; }
        public int SuccessfulRecords { get; private set; }
        public int FailedRecords { get; private set; }
        public ImportStatus Status { get; private set; }

        public static Import Start(string schoolId, int totalRecords, DateTimeOffset receivedAt)
        {
            return new Import
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolId,
                ReceivedAt = receivedAt,
                TotalRecords = totalRecords,
                SuccessfulRecords = 0,
                FailedRecords = 0,
                Status = ImportStatus.Pending
            };
        }

        public void Complete(int successful, int failed)
        {
            SuccessfulRecords = successful;
            FailedRecords = failed;
            Status = ResolveStatus(successful, failed);
        }

        private static ImportStatus ResolveStatus(int successful, int failed)
        {
            if (successful == 0 && failed > 0)
            {
                return ImportStatus.Failed;
            }

            if (failed > 0)
            {
                return ImportStatus.CompletedWithErrors;
            }

            return ImportStatus.Completed;
        }
    }
}
