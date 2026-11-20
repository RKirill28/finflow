namespace FinFlow.Domain.Exceptions;

public class BudgetServiceException : Exception
{
    public BudgetServiceException(string message) : base(message)
    {
    }
}