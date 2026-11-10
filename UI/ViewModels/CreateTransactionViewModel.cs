using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinFlow.Domain.Exceptions;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public record TransactionTypeOption(TransactionType Value, string Title)
{
    public override string ToString() => Title;
};

public partial class CreateTransactionViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ILogger<CreateTransactionViewModel> _logger;
    private readonly INavigationService _navigation;
    private readonly ITransactionService _transactionService;
    private readonly IAccountService _accountService;
    private readonly ICategoryService _categoryService;
    private readonly INotificationService _notifications;

    [ObservableProperty] private int? _selectedSourceAccountId;
    [ObservableProperty] private int? _selectedTargetAccountId;
    [ObservableProperty] private decimal _amount;
    [ObservableProperty] private string? _description;
    [ObservableProperty] private int? _selectedCategoryId;
    [ObservableProperty] private List<Account> _accounts = new();
    [ObservableProperty] private IReadOnlyList<Category> _categories = [];

    private List<Category> _allCategories = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSourceVisible))]
    [NotifyPropertyChangedFor(nameof(IsTargetVisible))]
    [NotifyPropertyChangedFor(nameof(IsCategoryVisible))]
    private TransactionType _selectedTransactionType = TransactionType.Expense;

    public bool IsSourceVisible => SelectedTransactionType is TransactionType.Expense or TransactionType.Transfer;
    public bool IsTargetVisible => SelectedTransactionType is TransactionType.Income or TransactionType.Transfer;
    public bool IsCategoryVisible => SelectedTransactionType != TransactionType.Transfer;

    public IReadOnlyList<TransactionTypeOption> TransactionTypeOptions { get; } =
    [
        new TransactionTypeOption(TransactionType.Income, "Доход"),
        new TransactionTypeOption(TransactionType.Expense, "Расход"),
        new TransactionTypeOption(TransactionType.Transfer, "Перевод"),
    ];

    public CreateTransactionViewModel(
        ILogger<CreateTransactionViewModel> logger,
        INavigationService navigation,
        ITransactionService transactionService,
        IAccountService accountService,
        ICategoryService categoryService,
        INotificationService notifications)
    {
        _logger = logger;
        _navigation = navigation;
        _transactionService = transactionService;
        _accountService = accountService;
        _categoryService = categoryService;
        _notifications = notifications;
    }

    public async Task InitializeAsync()
    {
        try
        {
            Accounts = await _accountService.GetAccountsAsync();
            if (Accounts.Count == 0)
            {
                _notifications.ShowError("У вас нету ни одного счета, поэтому операция не возможна");
                _navigation.NavigateTo<TransactionsViewModel>();
                return;
            }

            _allCategories = await _categoryService.GetCategoriesAsync();
            ApplyCategoryFilter();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Не удалось загрузить счета");
            _notifications.ShowError("Не удалось загрузить ваши счета");
        }
    }

    // это метод, который создает CommunityToolkitMvvm у себя под капотом
    partial void OnSelectedTransactionTypeChanged(TransactionType value)
    {
        SelectedCategoryId = null;
        ApplyCategoryFilter();
    }

    private void ApplyCategoryFilter()
    {
        var type = SelectedTransactionType == TransactionType.Income ? CategoryType.Income : CategoryType.Expense;
        Categories = _allCategories.Where(x => x.Type == type).ToList();
    }

    [RelayCommand]
    private async Task CreateTransactionAsync()
    {
        try
        {
            Transaction transaction = new()
            {
                SourceAccountId = IsSourceVisible ? SelectedSourceAccountId : null,
                TargetAccountId = IsTargetVisible ? SelectedTargetAccountId : null,
                Amount = Amount,
                Description = Description,
                Type = SelectedTransactionType,
                CategoryId = IsCategoryVisible ? SelectedCategoryId : null,
                Date = DateTime.UtcNow,
            };
            await _transactionService.CreateTransactionAsync(transaction);
            _notifications.ShowSuccess("Успешно выполнил операцию");
            _navigation.NavigateTo<TransactionsViewModel>();
            WeakReferenceMessenger.Default.Send(new AccountsChangedMessage());
        }
        catch (TransactionServiceException e)
        {
            _logger.LogError(e, "Не удалось создать транзакцию");
            _notifications.ShowError(e.Message);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Не удалось создать транзакцию");
            _notifications.ShowError("Не удалось выполнить операцию, смотри логи");
        }
    }

    [RelayCommand]
    private void GoToBack()
    {
        _navigation.NavigateTo<TransactionsViewModel>();
    }
}