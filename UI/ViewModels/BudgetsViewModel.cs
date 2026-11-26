using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinFlow.Data.Mappers;
using FinFlow.Domain.Exceptions;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class BudgetsViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ILogger<BudgetsViewModel> _logger;
    private readonly IBudgetService _budgetService;
    private readonly INotificationService _notificationService;
    private readonly INavigationService _navigationService;
    
    [ObservableProperty] private List<BudgetRow> _budgets;

    public BudgetsViewModel(
        ILogger<BudgetsViewModel> logger,
        IBudgetService budgetService,
        INavigationService navigationService,
        INotificationService notificationService)
    {
        _logger = logger;
        _budgetService = budgetService;
        _notificationService = notificationService;
        _navigationService = navigationService;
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

    [RelayCommand]
    private void GoToCreateBudget()
    {
        _navigationService.NavigateTo<CreateBudgetViewModel>();
    }

    [RelayCommand]
    private async Task Remove(int budgetId)
    {
        try
        {
            await _budgetService.DeleteBudgetAsync(budgetId);
            _notificationService.ShowSuccess("Успешно удалил");
            await InitializeAsync();
        }
        catch (BudgetServiceException e)
        {
            _notificationService.ShowError(e.Message);
        }
    }

    [RelayCommand]
    private void Edit(int budgetId)
    {
        _navigationService.NavigateTo<CreateBudgetViewModel>(vm => vm.EditBudgetId = budgetId);
    }
}