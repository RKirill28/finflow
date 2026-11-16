namespace FinFlow.Domain.Models;

// это кароче запись типа трата за день
public sealed record DailyExpense(DateTime Day, decimal Total);