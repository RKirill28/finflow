using CommunityToolkit.Mvvm.Input;
using FinFlow.Services.Interfaces;

namespace FinFlow.UI.ViewModels;

public partial class TransactionsViewModel : ViewModelBase
{
    private readonly INavigationService _navigationServcice;

    public TransactionsViewModel(INavigationService navigationServcice)
    {
        _navigationServcice = navigationServcice;
    }


    [RelayCommand]
    private void CreateTransaction()
    {
        _navigationServcice.NavigateTo<CreateTransactionViewModel>();
    }
}