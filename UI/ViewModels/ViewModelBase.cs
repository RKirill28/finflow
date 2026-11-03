using CommunityToolkit.Mvvm.ComponentModel;

namespace FinFlow.UI.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty] private string _errorMessage = string.Empty; 
}