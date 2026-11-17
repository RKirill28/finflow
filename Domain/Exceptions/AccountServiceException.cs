namespace FinFlow.Domain.Exceptions;

public class AccountServiceException : Exception
{
    public AccountServiceException(string message) : base(message)
    {}
}