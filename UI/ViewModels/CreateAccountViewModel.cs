using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class CreateAccountViewModel : ViewModelBase
{
    private readonly ILogger<CreateAccountViewModel> _logger;
    private readonly INavigationService _navigation;
    private readonly IAccountService _accountService;
    private readonly INotificationService _notifications;
        
    [ObservableProperty] private string _name;
    [ObservableProperty] private decimal _balance;
    [ObservableProperty] private bool _isPersonal = true;
    [ObservableProperty] private AccountType _accountType;
    [ObservableProperty] private CardType? _cardType;
    
    public CreateAccountViewModel(
        IAccountService accountService,
        INavigationService navigation,
        INotificationService notifications,
        ILogger<CreateAccountViewModel> logger)
    {
        _accountService = accountService;
        _navigation = navigation;
        _logger = logger;
        _notifications = notifications;
    }
    
    [RelayCommand]
    private void GoToHome()
    {
        _navigation.NavigateTo<HomeViewModel>();
    }
}