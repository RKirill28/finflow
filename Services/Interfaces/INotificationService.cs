using System.Collections.ObjectModel;
using FinFlow.Services.Notifications;

namespace FinFlow.Services.Interfaces;

public interface INotificationService
{
    // Только для чтения снаружи: добавлять и удалять можно через методы ниже
    ReadOnlyObservableCollection<NotificationItem> Items { get; }

    void ShowError(string message);
    void ShowSuccess(string message);
    void ShowInfo(string message);

    void Dismiss(NotificationItem item);
}