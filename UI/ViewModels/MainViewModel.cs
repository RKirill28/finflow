using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Messages;
using FinFlow.Services.Notifications;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace FinFlow.UI.ViewModels;

public partial class MainViewModel : ViewModelBase, IAsyncInitializable, IRecipient<AccountsChangedMessage>
{
    private readonly IAccountService _accountService;
    private readonly ILogger<MainViewModel> _logger;

    public INavigationService Navigation { get; }
    public INotificationService Notifications { get; }

    [ObservableProperty] private ViewModelBase? _currentView;
    [ObservableProperty] private decimal _totalBalance;
    [ObservableProperty] private bool _isDarkTheme;


    public MainViewModel(
        INavigationService navigationService,
        IAccountService accountService,
        INotificationService notifications,
        ILogger<MainViewModel> logger)
    {
        _accountService = accountService;
        _logger = logger;
        Navigation = navigationService;
        Notifications = notifications;
        
        // Подписка на сообщения (слабая ссылка: подписчик не "залипнет" в памяти)
        WeakReferenceMessenger.Default.Register(this);

        Navigation.NavigateTo<HomeViewModel>();

        // MainViewModel не проходит через NavigationService, поэтому инициализируем сами
        _ = InitializeAsync();
    }

    public async Task InitializeAsync()
    {
        try
        {
            TotalBalance = await _accountService.GetTotalBalanceAsync();
            _logger.LogInformation("Успешно загрузил общий баланс");
            Notifications.ShowSuccess("Успешно загрузил общий баланс");
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "28P01")
            {
                _logger.LogError(ex, "Ошибка аутентификации в БД");
                Notifications.ShowError("Ошибка аутентификации в БД");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить общий баланс");
            Notifications.ShowError("Не удалось загрузить общий баланс");
        }
    }

    // Вызывается мессенджером, когда кто-то отправил AccountsChangedMessage
    public void Receive(AccountsChangedMessage message)
    {
        _ = InitializeAsync();
    }

    // вот этим мы убираем сообщение с экрана
    [RelayCommand]
    private void DismissNotification(NotificationItem? item)
    {
        if (item is not null)
            Notifications.Dismiss(item);
    }

    [RelayCommand]
    private void SelectHomeView()
    {
        Navigation.NavigateTo<HomeViewModel>();
    }

    [RelayCommand]
    private void SelectTransactionView()
    {
        Navigation.NavigateTo<TransactionsViewModel>();
    }

    [RelayCommand]
    private void Navigate(Type? viewModelType)
    {
        if (viewModelType == null) return;
        Navigation.NavigateTo(viewModelType);
    }

    [RelayCommand]
    private void ButtonDontWork()
    {
        Notifications.ShowInfo("Опа, а это кнопка пока не работает");
    }
    
    [RelayCommand]
    private void GoToCreateAccount()
    {
        Navigation.NavigateTo<CreateAccountViewModel>();
    }
    
    [RelayCommand]
    private void GoToAccounts()
    {
        Navigation.NavigateTo<AccountsViewModel>();
    }
    
    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;

        var source = IsDarkTheme
            ? "pack://application:,,,/Themes/DarkColors.xaml"
            : "pack://application:,,,/Themes/Colors.xaml";

        var merged = System.Windows.Application.Current.Resources.MergedDictionaries;
        merged[0] = new System.Windows.ResourceDictionary { Source = new Uri(source) };
    }
}
