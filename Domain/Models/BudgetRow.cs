namespace FinFlow.Domain.Models;

public record BudgetRow(
    int Id,
    string Name,
    string? AccountName,
    string CategoryName,
    string LimitText,
    string Progress,
    string Period,
    BudgetStatus Status);