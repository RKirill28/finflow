using CommunityToolkit.Mvvm.ComponentModel;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class CreateBudgetViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ILogger<CreateBudgetViewModel> _logger;
    private readonly IBudgetService _budgetService;
    private readonly INotificationService _notificationService;
    
    private IReadOnlyList<BudgetPeriodOption> _budgetPeriodOptions = [
        new BudgetPeriodOption(BudgetPeriod.Month, "На месяц"),
        new BudgetPeriodOption(BudgetPeriod.Year, "На год"),
        new BudgetPeriodOption(BudgetPeriod.Week, "На неделю")
    ];
    
    [ObservableProperty] BudgetPeriodOption _selectedPeriodOption;
    
    public CreateBudgetViewModel(
        ILogger<CreateBudgetViewModel> logger,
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
            SelectedPeriodOption = _budgetPeriodOptions[0];

        }
        catch (Exception e)
        {
            _logger.LogError(e, "Ошибка при загрузке страницы создания бюджета");
            _notificationService.ShowError("Неизвестная ошибка при загрузке страницы");
        }
    }
}