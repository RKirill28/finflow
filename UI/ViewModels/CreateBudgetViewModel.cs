using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinFlow.Domain.Exceptions;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class CreateBudgetViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ILogger<CreateBudgetViewModel> _logger;
    private readonly IBudgetService _budgetService;
    private readonly INotificationService _notificationService;
    private readonly ICategoryService _categoryService;
    private readonly IAccountService _accountService;
    private readonly INavigationService _navigationService;

    [ObservableProperty] private IReadOnlyList<BudgetPeriodOption> _budgetPeriodOptions =
    [
        new BudgetPeriodOption(BudgetPeriod.Month, "На месяц"),
        new BudgetPeriodOption(BudgetPeriod.Year, "На год"),
        new BudgetPeriodOption(BudgetPeriod.Week, "На неделю")
    ];

    [ObservableProperty] BudgetPeriodOption _selectedPeriodOption;
    [ObservableProperty] private IReadOnlyList<Category> _categories = [];
    [ObservableProperty] private int? _selectedCategoryId;
    [ObservableProperty] private int? _selectedSourceAccountId;
    [ObservableProperty] private List<Account> _accounts = new();
    [ObservableProperty] private decimal _budgetLimit;
    [ObservableProperty] private string _name;
    [ObservableProperty] private string _btnText = "Создать бюджет";

    [ObservableProperty] private string _headerText = "Создание бюджета";
    [ObservableProperty] private bool _isEditBudget = false;

    public int? EditBudgetId { get; set; } = null;

    public CreateBudgetViewModel(
        ILogger<CreateBudgetViewModel> logger,
        IBudgetService budgetService,
        IAccountService accountService,
        ICategoryService categoryService,
        INavigationService navigationService,
        INotificationService notificationService)
    {
        _logger = logger;
        _budgetService = budgetService;
        _notificationService = notificationService;
        _categoryService = categoryService;
        _accountService = accountService;
        _navigationService = navigationService;
    }

    public async Task InitializeAsync()
    {
        try
        {
            SelectedPeriodOption = BudgetPeriodOptions[0];
            Categories = (await _categoryService.GetCategoriesAsync()).Where(x => x.Type == CategoryType.Expense)
                .ToArray();
            Accounts = await _accountService.GetAccountsByPersonalAsync(true);

            if (EditBudgetId is not null)
            {
                IsEditBudget = true;
                HeaderText = "Изменение бюджета";
                BtnText = "Изменить бюджет";

                var budget = await _budgetService.GetBudgetById(EditBudgetId.Value);
                if (budget is null)
                {
                    _notificationService.ShowError("Указанный бюджет не найдет для изменения");
                    _navigationService.NavigateTo<BudgetsViewModel>();
                    return;
                }

                Name = budget.Name;
                BudgetLimit = budget.Limit;
                SelectedCategoryId = budget.CategoryId;
                SelectedSourceAccountId = budget.AccountId;
                SelectedPeriodOption = BudgetPeriodOptions.First(x => x.Value == budget.Period);
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Ошибка при загрузке страницы создания бюджета");
            _notificationService.ShowError("Неизвестная ошибка при загрузке страницы");
        }
    }

    [RelayCommand]
    private async Task CreateBudget()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                _notificationService.ShowError("Необходимо указать название");
                return;
            }

            if (BudgetLimit <= 0)
            {
                _notificationService.ShowError("Лимит должен быть меньше и не равен нулю");
                return;
            }

            if (SelectedCategoryId is null)
            {
                _notificationService.ShowError("Необходимо указать категорию");
                return;
            }

            var budget = new Budget()
            {
                Name = Name,
                AccountId = SelectedSourceAccountId,
                CategoryId = SelectedCategoryId!.Value,
                Limit = BudgetLimit,
                Period = SelectedPeriodOption.Value
            };
            await _budgetService.CreateBudgetAsync(budget);
            _notificationService.ShowSuccess("Успешно создал бюджет");
            GoToBack();
        }
        catch (BudgetServiceException e)
        {
            _notificationService.ShowError(e.Message);
        }
    }

    [RelayCommand]
    private async Task EditBudget()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            _notificationService.ShowError("Необходимо указать название");
            return;
        }

        if (BudgetLimit <= 0)
        {
            _notificationService.ShowError("Лимит должен быть меньше и не равен нулю");
            return;
        }

        if (SelectedCategoryId is null)
        {
            _notificationService.ShowError("Необходимо указать категорию");
            return;
        }

        try
        {
            await _budgetService.UpdateBudgetAsync(EditBudgetId!.Value, Name, SelectedSourceAccountId,
                SelectedCategoryId!.Value, SelectedPeriodOption.Value, BudgetLimit);
            GoToBack();
        }
        catch (BudgetServiceException e)
        {
            _notificationService.ShowError(e.Message);
        }
    }

    [RelayCommand]
    private void GoToBack()
    {
        _navigationService.NavigateTo<BudgetsViewModel>();
    }

    [RelayCommand]
    private async Task Execute()
    {
        if (IsEditBudget)
        {
            await EditBudget();
        }
        else
        {
            await CreateBudget();
        }
    }
}