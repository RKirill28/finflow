namespace FinFlow.Domain.Models;

public sealed record AnalyticsPeriodOption(AnalyticsPeriod Value, string Title)
{
    public override string ToString() => Title;
}
