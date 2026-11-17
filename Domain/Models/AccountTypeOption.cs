namespace FinFlow.Domain.Models;

public sealed record AccountTypeOption(AccountType Value, string Title)
{
    public override string ToString() => Title;
};
