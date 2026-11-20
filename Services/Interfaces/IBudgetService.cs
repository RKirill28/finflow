using FinFlow.Domain.Models;

namespace FinFlow.Services.Interfaces;

public interface IBudgetService
{
    Task <List<BudgetProgress>> GetBudgetsAsync(CancellationToken cancellationToken = default);
    Task CreateBudgetAsync(Budget budget, CancellationToken cancellationToken = default);
    Task DeleteBudgetAsync(int budgetId, CancellationToken cancellationToken = default);
}