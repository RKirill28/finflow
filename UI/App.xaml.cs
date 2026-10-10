using System.Windows;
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

namespace FinFlow.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
        _host = Host.CreateDefaultBuilder().ConfigureServices((context, services) =>
        {
            string connectionString = context.Configuration.GetConnectionString("DefaultConnection")
                                      ?? throw new InvalidOperationException("Connection string is null");

            services.AddDbContextFactory<AppDbContext>(
                options => options.UseNpgsql(connectionString));
            
            services.AddTransient<IAccountService, AccountService>();
            services.AddSingleton<Func<Type, ObservableObject>>(provider => 
                viewModelType => (ObservableObject)provider.GetRequiredService(viewModelType));
            services.AddSingleton<INavigationService, NavigationService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<HomeViewModel>();
            services.AddTransient<CreateAccountViewModel>();
            services.AddTransient<TransactionsViewModel>();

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
        await _host.StartAsync();

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
        
        base.OnStartup(e);
    }
}