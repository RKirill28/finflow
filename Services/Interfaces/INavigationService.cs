using CommunityToolkit.Mvvm.ComponentModel;

namespace FinFlow.Services.Interfaces;

public interface INavigationService
{
    void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
    void NavigateTo(Type viewModelType);
}