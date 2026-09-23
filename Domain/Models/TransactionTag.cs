namespace FinFlow.Domain.Models;

public class TransactionTag
{
    public int Id { get; set; }
    public int TransactionsId { get; set; }
    public int TagsId { get; set; }
    public Transaction Transaction { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}