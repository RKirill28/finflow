using System.Windows;
using System.Windows.Threading;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using FinFlow.Data;
using FinFlow.Services;
using FinFlow.Services.Interfaces;
using FinFlow.UI.ViewModels;
using FinFlow.UI.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FinFlow.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("ru-RU");
        _host = Host.CreateDefaultBuilder().ConfigureServices((context, services) =>
        {
            string connectionString = context.Configuration.GetConnectionString("DefaultConnection")
                                      ?? throw new InvalidOperationException("Connection string is null");

            services.AddDbContextFactory<AppDbContext>(options => options.UseNpgsql(connectionString));

            services.AddTransient<IAccountService, AccountService>();
            services.AddTransient<IBudgetService, BudgetService>();
            services.AddTransient<ICardTypeService, CardTypeService>();
            services.AddTransient<ITransactionService, TransactionService>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddSingleton<Func<Type, ObservableObject>>(provider =>
                viewModelType => (ObservableObject)provider.GetRequiredService(viewModelType));
            services.AddSingleton<INavigationService, NavigationService>();

            // Один общий список уведомлений на всё приложение
            services.AddSingleton<INotificationService, NotificationService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<HomeViewModel>();
            services.AddTransient<AnalyticViewModel>();
            services.AddTransient<CreateAccountViewModel>();
            services.AddTransient<TransactionsViewModel>();
            services.AddTransient<CreateTransactionViewModel>();
            services.AddTransient<AccountsViewModel>();
            services.AddTransient<BudgetsViewModel>();
            services.AddTransient<CreateBudgetViewModel>();

            services.AddSingleton<MainWindow>();
        }).Build();
    }


    protected override void OnExit(ExitEventArgs e)
    {
        _host.StopAsync().GetAwaiter().GetResult();
        _host.Dispose();

        base.OnExit(e);
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        // Страховка: любое необработанное исключение в UI-потоке
        // (команды, обработчики, async void) попадёт сюда, а не уронит приложение
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        try
        {
            await _host.StartAsync();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            // Окна ещё нет, toast показывать негде, поэтому здесь честный MessageBox
            MessageBox.Show(ex.Message, "FinFlow: не удалось запуститься",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        base.OnStartup(e);
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var logger = _host.Services.GetRequiredService<ILogger<App>>();
        logger.LogError(e.Exception, "Необработанное исключение в UI-потоке");

        _host.Services.GetRequiredService<INotificationService>()
            .ShowError("Что-то пошло не так. Подробности в логе.");

        e.Handled = true; // не закрываем приложение
    }
}