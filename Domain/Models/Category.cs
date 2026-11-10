using System.ComponentModel.DataAnnotations;

namespace FinFlow.Domain.Models;

public class Category
{
    public int Id { get; set; }
    [MaxLength(30)] public required string Name { get; set; }
    [MaxLength(7)] public required string Color { get; set; }
    [MaxLength(255)] public required string Icon { get; set; }
    public CategoryType Type { get; set; }
    
    public override string ToString() => Name;
}