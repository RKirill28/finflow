using System.Windows.Input;
using FinFlow.UI.Infrastructure;
using FinFlow.Domain.Models;

namespace FinFlow.UI.ViewModels;

public class MainViewModel : ViewModelBase
{
    private ViewModelBase _currentView;
    private NavigationTab _activeTab = NavigationTab.Home;
    
    public ViewModelBase CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }
    
    public HomeViewModel HomeVM { get; } = new();
    public TransactionsViewModel TransactionVM { get; } = new();
    
    public NavigationTab ActiveTab
    {
        get => _activeTab;
        set => SetProperty(ref _activeTab, value);
    }
    
    public ICommand SelectTabCommand { get; }

    public MainViewModel()
    {
        SelectTabCommand = new RelayCommand(parameter =>
        {
            // Приводим parameter из object в NavigationTab, если object это NavigationTab
            if (parameter is NavigationTab tab)
            {
                SwitchTab(tab);
                Console.WriteLine("Selected Tab: " + tab.ToString());
            }
        });
        SwitchTab(NavigationTab.Home);
    }

    private void SwitchTab(NavigationTab tab)
    {
        ActiveTab = tab;
        CurrentView = tab switch
        {
            NavigationTab.Home => HomeVM,
            NavigationTab.Transactions => TransactionVM,
            _ => HomeVM,
        };
    }
}