namespace FinFlow.Domain.Models;

public record BudgetRow(
    int Id,
    string Name,
    string? AccountName,
    string CategoryName,
    string LimitText,
    double ProgressPercentage,
    string Comment,
    string Period,
    BudgetStatus Status);