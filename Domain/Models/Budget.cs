using System.ComponentModel.DataAnnotations;

namespace FinFlow.Domain.Models;

public class Budget
{
    public int Id { get; set; }
    [MaxLength(30)] public required string Name { get; set; }
    public decimal Limit { get; set; }
    public BudgetPeriod Period { get; set; }
    
    // на самом деле без Category незя будет
    public Category? Category { get; set; }
    public int? CategoryId { get; set; }
    
    // необязательная привязка бюджета к конкретному счету
    public Account? Account { get; set; }
    public int? AccountId { get; set; }
}