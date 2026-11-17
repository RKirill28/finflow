namespace FinFlow.Domain.Models;

public sealed record TransactionTypeOption(TransactionType Value, string Title)
{
    public override string ToString() => Title;
};
