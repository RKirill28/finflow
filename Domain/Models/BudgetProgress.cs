namespace FinFlow.Domain.Models;

public record BudgetProgress(
    int Id,
    string Name,
    string CategoryName,
    BudgetPeriod Period,
    string? AccountName,
    decimal Limit,
    decimal Spent);