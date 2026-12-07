namespace FinFlow.Domain.Models;

public record TransactionRow(
    string Title,
    string Subtitle,
    string AmountText,
    string? Description,
    string Type,
    string Date);
