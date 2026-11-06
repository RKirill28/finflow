using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI.ViewModels;


public sealed record AccountTypeOption(AccountType Value, string Title)
{
    public override string ToString() => Title;
};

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
    [ObservableProperty] private CardType? _selectedCardType;
    [ObservableProperty] private bool _isCardTypeVisible;

    public IReadOnlyList<AccountTypeOption> AccountTypeOptions { get; } =
    [
        new AccountTypeOption(AccountType.Card, "Банковская карта"),
        new AccountTypeOption(AccountType.Credit, "Кредитная карта"),
        new AccountTypeOption(AccountType.Cash, "Наличные"),
        new AccountTypeOption(AccountType.Investment, "Инвестиции")
    ];

    public List<CardType> CardTypes { get; } = new();
    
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
        
        _ = InitializeAsync();
    }


    public async Task InitializeAsync()
    {
        try
        {
            var cardTypes = await _cardTypeService.GetCardTypesAsync();
            CardTypes.Clear();
            CardTypes.AddRange(cardTypes);
        } catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить типы карт");
            _notifications.ShowError("Не удалось загрузить типы карт");
        }
        
    }

    partial void OnSelectedAccountTypeChanged(AccountType value)
    {
        IsCardTypeVisible = value == AccountType.Card || value == AccountType.Credit;
    }
    
    [RelayCommand]
    private async Task CreateAccountAsync() {
        if (string.IsNullOrWhiteSpace(Name))
        {
            _notifications.ShowError("Название счета обязательно!");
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
                CardTypeId = IsCardTypeVisible ? SelectedCardType?.Id : null
            };

            await _accountService.CreateAccountAsync(account);

            WeakReferenceMessenger.Default.Send(new AccountsChangedMessage());
            
            _notifications.ShowSuccess("Счет успешно создан!");
            _navigation.NavigateTo<HomeViewModel>();
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при создании счета");
            _notifications.ShowError("Какая-та ошибка помешала создать счет :(");
        }
    }
    
    [RelayCommand]
    private void GoToHome()
    {
        _navigation.NavigateTo<HomeViewModel>();
    }
}