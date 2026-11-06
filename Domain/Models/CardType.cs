namespace FinFlow.Domain.Models;

public class CardType
{
    public int Id { get; set; }
    public required string Name { get; set; }
    
    public override string ToString() => Name;
}