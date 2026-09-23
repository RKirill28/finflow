using System.Windows;

using FinFlow.Data;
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
        _host = Host.CreateDefaultBuilder().ConfigureServices((context, services) =>
        {
            string connectionString = context.Configuration.GetConnectionString("DefaultConnection")
                                      ?? throw new InvalidOperationException("Connection string is null");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddTransient<HomeViewModel>();
            services.AddTransient<TransactionsViewModel>();

            services.AddSingleton<MainWindow>();
        }).Build();
    }


    protected override async void OnExit(ExitEventArgs e)
    {
        using (_host)
            await _host.StopAsync();
        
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