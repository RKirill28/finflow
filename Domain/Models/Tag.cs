using System.ComponentModel.DataAnnotations;

namespace FinFlow.Domain.Models;

public class Tag
{
    public int Id { get; set; }
    [MaxLength(20)]
    public string Name { get; set; }

    public List<TransactionTag> TransactionTags { get; } = [];
}