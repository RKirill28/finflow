using CommunityToolkit.Mvvm.ComponentModel;
using FinFlow.Services.Interfaces;

namespace FinFlow.Services;


public partial class NavigationService : ObservableObject, INavigationService
{
    private readonly Func<Type, ObservableObject> _viewModelFactory;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentViewType))]
    private ObservableObject? _currentView;

    public Type? CurrentViewType => CurrentView?.GetType();

    public NavigationService(Func<Type, ObservableObject> viewModelFactory)
    {
        _viewModelFactory = viewModelFactory;
    }

    public void NavigateTo(Type viewModelType)
    {
        CurrentView = _viewModelFactory(viewModelType);
    }
    
    public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
    {
        NavigateTo(typeof(TViewModel));
    }
}