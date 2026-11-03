namespace FinFlow.Domain.Models;

public class TransactionTag
{
    public int Id { get; set; }
    
    public int TransactionId { get; set; }
    public required Transaction Transaction { get; set; }
    public required Tag Tag { get; set; }
    public int TagId { get; set; }
}