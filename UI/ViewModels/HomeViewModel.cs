using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Extensions.Logging;
using SkiaSharp;


// Бд отдает сумму расходов на каждую категорию для диграмм 
// сделать view для расчета расходов, одним запросом или тремя?
// под каждую категорию расходов отдельный record CategoryExpense, с полями Value, Title и ее цвет Fill

namespace FinFlow.UI.ViewModels;

public partial class HomeViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;
    private readonly INavigationService _navigation;
    private readonly INotificationService _notifications;
    private readonly ILogger<HomeViewModel> _logger;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private ObservableCollection<Account> _accounts = new();

    [ObservableProperty] private Account? _cashAccount;
    [ObservableProperty] private Account? _investAccount;
    [ObservableProperty] private Account? _selectedAccount;

    [ObservableProperty] private bool _hasCashAccount;
    [ObservableProperty] private bool _hasInvestAccount;
    [ObservableProperty] private bool _hasCardAccount;
    
    [ObservableProperty] private ISeries[] _series = [];
    [ObservableProperty] private bool _hasExpenses;

    private INotificationService Notifications { get; }

    private List<Account> _cardAccounts = new();
    private int _currentCardIndex = 0;

    public HomeViewModel(
        IAccountService accountService,
        ITransactionService transactionService,
        INavigationService navigation,
        INotificationService notifications,
        ILogger<HomeViewModel> logger)
    {
        _accountService = accountService;
        _transactionService = transactionService;
        _navigation = navigation;
        _logger = logger;
        Notifications = notifications;
    }

    private static SKColor ParseColor(string hex) => 
        SKColor.TryParse(hex, out var color) ? color : SKColors.Gray;
    
    public async Task InitializeAsync()
    {
        IsLoading = true;
        try
        {
            HasCashAccount = await _accountService.HasAccountByTypeAsync(AccountType.Cash);
            if (HasCashAccount)
                CashAccount = await _accountService.GetAccountByTypeAsync(AccountType.Cash);

            HasInvestAccount = await _accountService.HasAccountByTypeAsync(AccountType.Investment);
            if (HasInvestAccount)
                InvestAccount = await _accountService.GetAccountByTypeAsync(AccountType.Investment);
            HasCardAccount = await _accountService.HasAccountByTypeAsync(AccountType.Card) || await _accountService.HasAccountByTypeAsync(AccountType.Credit);

            var cardAccounts = await _accountService.GetAccountsByTypeAsync(AccountType.Card);
            var creditAccounts = await _accountService.GetAccountsByTypeAsync(AccountType.Credit);

            _cardAccounts.AddRange(cardAccounts);
            _cardAccounts.AddRange(creditAccounts);
            
            UpdateCurrentCard();

            var now = DateTime.Now;
            var fromUtc = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Local).ToUniversalTime();
            var toUtc = DateTime.UtcNow;
            
            var expensesSum = await _transactionService.GetExpenseSum(fromUtc, toUtc);

            Series = expensesSum.Select(e => (ISeries)new PieSeries<double>
            {
                Values = new [] {(double)e.Total},
                Name = e.Name,
                Fill = new SolidColorPaint(ParseColor(e.Color))
            }).ToArray();
            HasExpenses = Series.Length > 0;
            
            _logger.LogInformation("Успешно загрузил счета");
            Notifications.ShowSuccess("Успешно загрузил счета");
        }
        catch (Exception ex)
        {
            // Подробности для разработчика: в лог. Короткая фраза для пользователя: toast.
            _logger.LogError(ex, "Не удалось загрузить главную страницу");
            Notifications.ShowError("Не удалось загрузить данные счетов");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateCurrentCard()
    {
        if (_cardAccounts.Count > 0)
            SelectedAccount = _cardAccounts[_currentCardIndex];
        else
            SelectedAccount = null;
    }

    [RelayCommand]
    private void NextCard()
    {
        if (_cardAccounts.Count <= 1)
            Notifications.ShowInfo("У вас нету больше карт, создайте новый счет");
        else
        {
            _currentCardIndex = (_currentCardIndex + 1) % _cardAccounts.Count;
            SelectedAccount = _cardAccounts[_currentCardIndex];
        }
    }

    [RelayCommand]
    private void GoToCreateAccount()
    {
        _navigation.NavigateTo<CreateAccountViewModel>();
    }
}