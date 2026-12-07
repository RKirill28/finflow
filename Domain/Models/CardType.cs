namespace FinFlow.Domain.Models;

public class CardType
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public override string ToString() => Name;
    public required string TextHexColor { get; set; }
    public required string StartHexColor { get; set; }
    public required string StopHexColor { get; set; }
    public required string BorderHexColor { get; set; }
}