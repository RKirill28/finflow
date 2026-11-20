namespace FinFlow.Domain.Models;

public sealed record BudgetPeriodOption(BudgetPeriod Value, string Title)
{
    public override string ToString() => Title;
}