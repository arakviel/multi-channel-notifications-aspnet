namespace MultiChannelNotificationsSample.Domain.ValueObjects;

/// <summary>
/// Перелік статусів повідомлення
/// </summary>
public enum NotificationStatus
{
    /// <summary>
    /// Повідомлення очікує відправлення
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Повідомлення успішно відправлено
    /// </summary>
    Sent = 1,

    /// <summary>
    /// Відправлення повідомлення не вдалося
    /// </summary>
    Failed = 2
}
