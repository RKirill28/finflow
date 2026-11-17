namespace FinFlow.Domain.Models;

public record TransactionFilterOption(TransactionType? Value, string Title)
{
    public override string ToString() => Title;
};
