using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Api.Contracts;

public sealed class ImportSummaryResponse
{
    public Guid ImportId { get; init; }
    public int Total { get; init; }
    public int Success { get; init; }
    public int Failed { get; init; }
    public ImportStatus Status { get; init; }
}
