using CommunityToolkit.Mvvm.ComponentModel;
using FinFlow.Data.Mappers;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class BudgetsViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ILogger<BudgetsViewModel> _logger;
    private readonly IBudgetService _budgetService;
    private readonly INotificationService _notificationService;
    
    [ObservableProperty] private List<BudgetRow> _budgets;

    public BudgetsViewModel(
        ILogger<BudgetsViewModel> logger,
        IBudgetService budgetService,
        INotificationService notificationService)
    {
        _logger = logger;
        _budgetService = budgetService;
        _notificationService = notificationService;
    }

    public async Task InitializeAsync()
    {
        try
        {
            Budgets = (await _budgetService.GetBudgetsAsync()).ToRows();
        }
        catch (Exception e)
        {
            _notificationService.ShowError("Не удалось загрузить бюджеты");
            _logger.LogError(e, "Ошибка при загрузке бюджетов");
        }
    }
}