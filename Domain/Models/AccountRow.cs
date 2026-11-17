namespace FinFlow.Domain.Models;

public record AccountRow(int Id, string Name, string BalanceText, string IsPersonal, string TypeText, bool IsArchived);