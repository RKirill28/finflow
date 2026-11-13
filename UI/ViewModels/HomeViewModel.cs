using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using Microsoft.Extensions.Logging;


// Бд отдает сумму расходов на каждую категорию для диграмм 
// сделать view для расчета расходов, одним запросом или тремя?
// под каждую категорию расходов отдельный record CategoryExpense, с полями Value, Title и ее цвет Fill

namespace FinFlow.UI.ViewModels;

public partial class HomeViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly IAccountService _accountService;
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

    private INotificationService Notifications { get; }

    private List<Account> _cardAccounts = new();
    private int _currentCardIndex = 0;

    public HomeViewModel(
        IAccountService accountService,
        INavigationService navigation,
        INotificationService notifications,
        ILogger<HomeViewModel> logger)
    {
        _accountService = accountService;
        _navigation = navigation;
        _logger = logger;
        Notifications = notifications;
    }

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


    public ISeries[] Series { get; set; } =
    {
        new PieSeries<int>() { Values = new int[] { 5 }, Name = "Home" },
        new PieSeries<int>() { Values = new int[] { 2 }, Name = "Food" },
        new PieSeries<int>() { Values = new int[] { 1 }, Name = "Entertainment" },
    };
}