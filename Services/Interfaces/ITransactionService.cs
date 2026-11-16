using FinFlow.Domain.Models; 

namespace FinFlow.Services.Interfaces;

public interface ITransactionService
{
    Task<Transaction> CreateTransactionAsync(Transaction transaction);
    Task<List<Transaction>> GetRecentAsync(int count, TransactionType? type = null, CancellationToken cancellationToken = default);
    Task<IOrderedEnumerable<CategoryExpense>> GetExpenseSum(DateTime fromUtc, DateTime toUtc,
        CancellationToken cancellationToken = default);
    Task<IOrderedEnumerable<DailyExpense>> GetExpensesByDay(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}