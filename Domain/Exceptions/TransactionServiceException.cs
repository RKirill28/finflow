namespace FinFlow.Domain.Exceptions;

public class TransactionServiceException : Exception
{
    public TransactionServiceException(string message) : base(message)
    {
    }
}