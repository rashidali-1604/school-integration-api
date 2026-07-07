namespace SchoolIntegration.Domain.Imports;

public class Import
{
    public Guid Id { get; private set; }
    public string SchoolId { get; private set; } = default!;
    public DateTimeOffset ReceivedAt { get; private set; }
    public int TotalRecords { get; private set; }
    public int SuccessfulRecords { get; private set; }
    public int FailedRecords { get; private set; }
    public ImportStatus Status { get; private set; }

    private Import() { }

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

        if (successful == 0 && failed > 0)
        {
            Status = ImportStatus.Failed;
        }
        else if (failed > 0)
        {
            Status = ImportStatus.CompletedWithErrors;
        }
        else
        {
            Status = ImportStatus.Completed;
        }
    }
}
