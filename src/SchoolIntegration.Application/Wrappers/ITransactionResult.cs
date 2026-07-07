namespace SchoolIntegration.Application.Wrappers
{
    public interface ITransactionResult
    {
        bool IsSuccessful { get; }

        string Message { get; }
    }
}
