using System.Collections.ObjectModel;
using System.Windows;
using FinFlow.Services.Interfaces;
using FinFlow.Services.Notifications;

namespace FinFlow.Services;

public sealed class NotificationService : INotificationService
{
    private const int MaxVisible = 4;

    private readonly ObservableCollection<NotificationItem> _items = new();

    public NotificationService()
    {
        Items = new ReadOnlyObservableCollection<NotificationItem>(_items);
    }

    public ReadOnlyObservableCollection<NotificationItem> Items { get; }

    public void ShowError(string message) =>
        Show(message, NotificationType.Error, TimeSpan.FromSeconds(10));

    public void ShowSuccess(string message) =>
        Show(message, NotificationType.Success, TimeSpan.FromSeconds(10));

    public void ShowInfo(string message) =>
        Show(message, NotificationType.Info, TimeSpan.FromSeconds(10));

    public void Dismiss(NotificationItem item) =>
        RunOnUi(() => _items.Remove(item));

    private void Show(string message, NotificationType type, TimeSpan lifetime)
    {
        var item = new NotificationItem(message, type);

        RunOnUi(() =>
        {
            _items.Add(item);

            // если уведомление заходит за зону видимости то удаляем самое первое
            while (_items.Count > MaxVisible)
                _items.RemoveAt(0);
        });

        _ = AutoDismissAsync(item, lifetime);
    }

    // Здесь ничего не может упасть (Task.Delay + Dismiss), поэтому fire-and-forget безопасен
    private async Task AutoDismissAsync(NotificationItem item, TimeSpan lifetime)
    {
        await Task.Delay(lifetime);
        Dismiss(item);
    }

    // ObservableCollection, привязанную к UI, можно менять только из UI-потока.
    // Если метод вызвали из другого потока, перекидываем вызов через Dispatcher.
    private static void RunOnUi(Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;

        if (dispatcher is null || dispatcher.CheckAccess())
            action();
        else
            dispatcher.Invoke(action);
    }
}