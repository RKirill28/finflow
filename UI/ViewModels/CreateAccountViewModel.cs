using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinFlow.Domain.Exceptions;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;

public partial class CreateAccountViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ILogger<CreateAccountViewModel> _logger;
    private readonly INavigationService _navigation;
    private readonly IAccountService _accountService;
    private readonly ICardTypeService _cardTypeService;
    private readonly INotificationService _notifications;

    [ObservableProperty] private string _name;
    [ObservableProperty] private decimal _balance;
    [ObservableProperty] private bool _isPersonal = true;
    [ObservableProperty] private AccountType _selectedAccountType = AccountType.Cash;
    [ObservableProperty] private int? _selectedCardTypeId;
    [ObservableProperty] private bool _isCardTypeVisible;
    [ObservableProperty] private IReadOnlyList<CardType> _cardTypes = [];

    [ObservableProperty] private string _headerText = "Создание счета";
    [ObservableProperty] private string _btnText = "Создать";

    [ObservableProperty] private bool _isEditAccount = false;

    public int? EditAccountId { get; set; } = null;

    public IReadOnlyList<AccountTypeOption> AccountTypeOptions { get; } =
    [
        new AccountTypeOption(AccountType.Card, "Банковская карта"),
        new AccountTypeOption(AccountType.Credit, "Кредитная карта"),
        new AccountTypeOption(AccountType.Cash, "Наличные"),
        new AccountTypeOption(AccountType.Investment, "Инвестиции")
    ];

    public CreateAccountViewModel(
        IAccountService accountService,
        ICardTypeService cardTypeService,
        INavigationService navigation,
        INotificationService notifications,
        ILogger<CreateAccountViewModel> logger)
    {
        _accountService = accountService;
        _cardTypeService = cardTypeService;
        _navigation = navigation;
        _logger = logger;
        _notifications = notifications;


        // InitializeAsync не вызываем потому что у нас класс реализует IAsyncInitializable
        // И его сам запускает NavigationService
    }


    public async Task InitializeAsync()
    {
        try
        {
            CardTypes = await _cardTypeService.GetCardTypesAsync();
            if (EditAccountId is not null)
            {
                IsEditAccount = true;
                HeaderText = "Изменение счета";
                BtnText = "Изменить";
                var acc = await _accountService.GetAccountByIdAsync(EditAccountId.Value);
                if (acc is null)
                {
                    _notifications.ShowError("Указанный счет не найдет для изменения");
                    _navigation.NavigateTo<AccountsViewModel>();
                    return;
                }

                Name = acc.Name;
                IsPersonal = acc.IsPersonal;
                SelectedCardTypeId = acc.CardType?.Id;
                SelectedAccountType = acc.Type;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить типы карт");
            _notifications.ShowError("Не удалось загрузить типы карт");
        }
    }

    partial void OnSelectedAccountTypeChanged(AccountType value)
    {
        IsCardTypeVisible = value == AccountType.Card || value == AccountType.Credit;
    }

    private async Task CreateAccountAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            _notifications.ShowError("Название счета обязательно!");
            return;
        }

        if ((SelectedAccountType == AccountType.Card || SelectedAccountType == AccountType.Credit) &&
            SelectedCardTypeId is null)
        {
            _notifications.ShowError("Тип карты обязателен!");
            return;
        }

        try
        {
            var account = new Account
            {
                Name = Name.Trim(),
                Balance = Balance,
                Type = SelectedAccountType,
                IsPersonal = IsPersonal,
                CardTypeId = IsCardTypeVisible ? SelectedCardTypeId : null
            };

            await _accountService.CreateAccountAsync(account);

            WeakReferenceMessenger.Default.Send(new AccountsChangedMessage());

            _notifications.ShowSuccess("Счет успешно создан!");
            _navigation.NavigateTo<HomeViewModel>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании счета");
            _notifications.ShowError(ex.Message);
        }
    }

    private async Task EditAccountAsync()
    {
        if (EditAccountId is not null)
        {
            try
            {
                await _accountService.UpdateAccountAsync(EditAccountId.Value, Name, IsPersonal, SelectedAccountType,
                    SelectedCardTypeId);
                WeakReferenceMessenger.Default.Send(new AccountsChangedMessage());
                GoToBack();
            }
            catch (AccountServiceException e)
            {
                _notifications.ShowError(e.Message);
            } 
        }
        else
            throw new Exception("Не указан счет для изменения");
    }

    [RelayCommand]
    private void GoToBack()
    {
        if (IsEditAccount)
            _navigation.NavigateTo<AccountsViewModel>();
        else
            _navigation.NavigateTo<HomeViewModel>();
    }
    
    [RelayCommand]
    private async Task ExecuteAsync()
    {
        if (IsEditAccount)
            await EditAccountAsync();
        else
            await CreateAccountAsync();
    }
}