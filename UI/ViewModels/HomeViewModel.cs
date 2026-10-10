using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;

namespace FinFlow.UI.ViewModels;


public partial class HomeViewModel : ViewModelBase
{
    private readonly IAccountService _accountService;
    public bool IsLoading { get; set; }
    public string ErrorMessage { get; set; }
    [ObservableProperty] private ObservableCollection<Account> _accounts = new();

    [ObservableProperty] private Account? _cashAccount;
    [ObservableProperty] private Account? _investAccount;
    [ObservableProperty] private Account? _selectedAccount;
    
    [ObservableProperty] private bool _hasCashAccount = false;
    [ObservableProperty] private bool _hasInvestAccount = false;
    
    
    [ObservableProperty]
    private bool _hasCardAccount = false;

    private readonly INavigationService _navigation;

    public HomeViewModel(IAccountService accountService, INavigationService navigation)
    {
        _navigation = navigation;
        _accountService = accountService;
    }

    [RelayCommand]
    private void GoToCreateAccount()
    {
        _navigation.NavigateTo<CreateAccountViewModel>();
    } 
    
    public HomeViewModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    private async Task InitializeAccountsAsync()
    {
        HasCashAccount = await _accountService.HasAccountByTypeAsync(AccountType.Cash);
        if (HasCashAccount)
            CashAccount = await _accountService.GetAccountByTypeAsync(AccountType.Cash);
        
        HasInvestAccount = await _accountService.HasAccountByTypeAsync(AccountType.Investment);
        if (HasInvestAccount)
            InvestAccount = await _accountService.GetAccountByTypeAsync(AccountType.Investment);
        
        HasCardAccount = await _accountService.HasAccountByTypeAsync(AccountType.Card);
        if (HasCardAccount) 
            SelectedAccount = await  _accountService.GetAccountByTypeAsync(AccountType.Card);
    }
    
    
    [RelayCommand]
    private async Task InitializeAsync(CancellationToken cancellationToken)
    {
        IsLoading = true;
        try
        {
            await InitializeAccountsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }
    
   public ISeries[] Series { get; set; } =
    {
        new PieSeries<int>()
        {
            Values = new int[] { 5 },
            Name = "Home",
        },
        new PieSeries<int>()
        {
            Values = new int[] { 2 },
            Name = "Food",
        },
        new PieSeries<int>()
        {
            Values = new int[] { 1 },
            Name = "Entertainment",
        },
    };
}