using CommunityToolkit.Mvvm.ComponentModel;
using FinFlow.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinFlow.Services;

public partial class NavigationService : ObservableObject, INavigationService
{
    private readonly Func<Type, ObservableObject> _viewModelFactory;
    private readonly ILogger<NavigationService> _logger;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(CurrentViewType))]
    private ObservableObject? _currentView;

    public Type? CurrentViewType => CurrentView?.GetType();

    public NavigationService(
        Func<Type, ObservableObject> viewModelFactory,
        ILogger<NavigationService> logger)
    {
        _viewModelFactory = viewModelFactory;
        _logger = logger;
    }

    public void NavigateTo(Type viewModelType, Action<ObservableObject>? configure = null)
    {
        // Уже на этой странице - ничего не делаем
        if (CurrentViewType == viewModelType) return;

        // Каждый раз создаём новую VM: данные всегда свежие
        var viewModel = _viewModelFactory(viewModelType);
        configure?.Invoke(viewModel);
        var previous = CurrentView;

        // Сначала показываем страницу (она сама покажет IsLoading), потом грузим данные
        CurrentView = viewModel;
        (previous as IDisposable)?.Dispose();

        if (viewModel is IAsyncInitializable initializable)
            _ = InitializeSafelyAsync(initializable);
    }
    
    public void NavigateTo(Type viewModelType) => NavigateTo(viewModelType, null);
    
    public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
    {
        NavigateTo(typeof(TViewModel));
    }

    public void NavigateTo<TViewModel>(Action<TViewModel>? configure) where TViewModel : ObservableObject
    {
        NavigateTo(typeof(TViewModel), vm => configure?.Invoke((TViewModel)vm));
    }

// Обёртка, чтобы исключения из InitializeAsync не пропадали молча
    private async Task InitializeSafelyAsync(IAsyncInitializable initializable)
    {
        try
        {
            await initializable.InitializeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка инициализации {ViewModel}", initializable.GetType().Name);
        }
    }
}