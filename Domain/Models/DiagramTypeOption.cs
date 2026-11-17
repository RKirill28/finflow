namespace FinFlow.Domain.Models;

public sealed record DiagramTypeOption(AnalyticsDiagramType Value, string Title)
{
    public override string ToString() => Title;
}
