using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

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
    
    public INotificationService Notifications { get; }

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

            HasCardAccount = await _accountService.HasAccountByTypeAsync(AccountType.Card);
            if (HasCardAccount)
                SelectedAccount = await _accountService.GetAccountByTypeAsync(AccountType.Card);
            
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