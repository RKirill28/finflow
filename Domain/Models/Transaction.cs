namespace FinFlow.Domain.Models;

public class Transaction
{
    public int Id { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public List<TransactionTag> TransactionTags { get; } = [];
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public int? SourceAccountId { get; set; }
    public Account? SourceAccount { get; set; }
    public int? TargetAccountId { get; set; }
    public Account? TargetAccount { get; set; }
}


public sealed record CategoryExpense(string Name, string Color, decimal Total);