using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinFlow.Data.Mappers;
using FinFlow.Domain.Exceptions;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class AccountsViewModel : ViewModelBase, IAsyncInitializable
{
    [ObservableProperty] private List<AccountRow> _accounts = new();
    
    private readonly INotificationService _notificationService;
    private readonly IAccountService _accountService;
    private readonly INavigationService _navigationService;
    private readonly ILogger<AccountsViewModel> _logger;

    public AccountsViewModel(INavigationService navigationService, IAccountService accountService,
        INotificationService notificationService, ILogger<AccountsViewModel> logger)
    {
        _notificationService = notificationService;
        _navigationService = navigationService;
        _accountService = accountService;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var accounts = await _accountService.GetAccountsAsync();
            Accounts = accounts.ToRows().OrderByDescending(x => x.Id).ToList();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError("Произошла ошибка при инициализации страницы счетов");
            _logger.LogError(ex, "Ошибка при инициализации страницы счета");
        }
    }

    [RelayCommand]
    private async Task ArchiveAsync(int accountId)
    {
        try
        {
            await _accountService.SetArchivedAsync(accountId);
            await InitializeAsync();
            WeakReferenceMessenger.Default.Send(new AccountsChangedMessage());
        }
        catch (AccountServiceException ex)
        {
            _notificationService.ShowError(ex.Message);
            _logger.LogError(ex, "Не удалось архивировать счет");
        }
        catch (Exception ex)
        {
            _notificationService.ShowError("Неизвестная ошибка при архивации счета");
            _logger.LogError(ex, "Не удалось архивировать счет");
        }
    }
    
    [RelayCommand]
    private async Task UnarchiveAsync(int accountId)
    {
        try
        {
            await _accountService.SetUnarchivedAsync(accountId);
            await InitializeAsync();
            WeakReferenceMessenger.Default.Send(new AccountsChangedMessage());
        }
        catch (AccountServiceException ex)
        {
            _notificationService.ShowError(ex.Message);
            _logger.LogError(ex, "Не удалось архивировать счет");
        }
        catch (Exception ex)
        {
            _notificationService.ShowError("Неизвестная ошибка при архивации счета");
            _logger.LogError(ex, "Не удалось архивировать счет");
        }
    }

    [RelayCommand]
    private void EditAccount(int accountId)
    {
        _navigationService.NavigateTo<CreateAccountViewModel>(vm => vm.EditAccountId = accountId);
    }

    [RelayCommand]
    private void GoToCreateAccount()
    {
        _navigationService.NavigateTo<CreateAccountViewModel>();
    }
}