using CommunityToolkit.Mvvm.ComponentModel;

namespace FinFlow.Services.Interfaces;

public interface INavigationService
{
    void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
    void NavigateTo<TViewModel>(Action<TViewModel>? configure) where TViewModel : ObservableObject;
    void NavigateTo(Type viewModelType);
}