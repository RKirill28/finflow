using System.ComponentModel.DataAnnotations;

namespace FinFlow.Domain.Models;

public class Category
{
    public int Id { get; set; }
    [MaxLength(30)]
    public string Name { get; set; }
    public string Color { get; set; }
    public string Icon { get; set; }
    
    public CategoryType Type { get; set; }
}

