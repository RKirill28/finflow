using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinFlow.Data.Mappers;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public record TransactionFilterOption(TransactionType? Value, string Title)
{
    public override string ToString() => Title;
};

public partial class TransactionsViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly INavigationService _navigationService;
    private readonly ITransactionService _transactionService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<TransactionsViewModel> _logger;
    
    public IReadOnlyList<TransactionFilterOption> TransactionFilterOptions { get; } =
    [
        new TransactionFilterOption(null, "Все"),
        new TransactionFilterOption(TransactionType.Expense, "Расход"),
        new TransactionFilterOption(TransactionType.Income, "Доход"),
        new TransactionFilterOption(TransactionType.Transfer, "Перевод"),
    ];
    
    [ObservableProperty] private TransactionFilterOption? _selectedTypeOptionFilter;
    [ObservableProperty] private List<TransactionRow> _transactions = new ();
    
    public TransactionsViewModel(
        INavigationService navigationService,
        ITransactionService transactionService,
        INotificationService notificationService,
        ILogger<TransactionsViewModel> logger)
    {
        _navigationService = navigationService;
        _transactionService = transactionService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        SelectedTypeOptionFilter = TransactionFilterOptions[0];
        await LoadTransactionsAsync();
        _notificationService.ShowSuccess("Загрузил транзакции");
    }

    public async Task LoadTransactionsAsync()
    {
        try
        {
            var allTransaction = await _transactionService.GetRecentAsync(10, SelectedTypeOptionFilter?.Value);
            Transactions = allTransaction.ToRows();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Какая-та ошибка при попытке загрузить");
            _notificationService.ShowError("Какая-та ошибка при инициализации страницы транзакций, смотри логи хз");
        }
    }

    partial void OnSelectedTypeOptionFilterChanged(TransactionFilterOption? value) => _ = LoadTransactionsAsync();

    [RelayCommand]
    private void CreateTransaction()
    {
        _navigationService.NavigateTo<CreateTransactionViewModel>();
    }
}