namespace FinFlow.Services.Notifications;

public enum NotificationType
{
    Info,
    Success,
    Error
}

// Именно class, а не record: у record равенство по значению, и Remove(item)
// мог бы удалить "двойника" с таким же текстом. У class сравнение по ссылке.
public sealed class NotificationItem
{
    public NotificationItem(string message, NotificationType type)
    {
        Message = message;
        Type = type;
    }

    public string Message { get; }
    public NotificationType Type { get; }
}