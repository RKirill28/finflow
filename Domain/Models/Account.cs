using System.ComponentModel.DataAnnotations;

namespace FinFlow.Domain.Models;

public class Account
{
    public int Id { get; set; }
    
    [MaxLength(30)]
    public required string Name { get; set; }
    
    public decimal Balance { get; set; }
    public string? Photo { get; set; }
    public bool IsPersonal { get; set; } = true;
    public bool IsArchived { get; set; } = false;
    
    public AccountType Type { get; set; }
    
    public int? CardTypeId { get; set; }
    public CardType? CardType { get; set; }
    
    public override string ToString() => $"{Name} {Balance.ToString("N2")}₽";
}