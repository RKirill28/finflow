using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;

namespace FinFlow.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IAccountService _accountService;
    public INavigationService Navigation { get; }
    [ObservableProperty] private ViewModelBase? _currentView;
    [ObservableProperty] private NavigationTab _activeTab = NavigationTab.Home;
    [ObservableProperty] private decimal _totalBalance;

    public MainViewModel(INavigationService navigationService, IAccountService accountService)
    {
        Navigation = navigationService;
        Navigation.NavigateTo<HomeViewModel>();
        _accountService = accountService;
    }
    
    [RelayCommand]
    private async Task InitializeAsync()
    {
        TotalBalance = await _accountService.GetTotalBalanceAsync();
    }

    [RelayCommand]
    private void SelectHomeView()
    {
        ActiveTab = NavigationTab.Home;
        Navigation.NavigateTo<HomeViewModel>();
    }
    
    [RelayCommand]
    private void SelectTransactionView()
    {
        ActiveTab = NavigationTab.Transactions;
        Navigation.NavigateTo<TransactionsViewModel>();
    }

    [RelayCommand]
    private void Navigate(Type? viewModelType)
    {
        if (viewModelType == null) return;
        Navigation.NavigateTo(viewModelType);
    }
}