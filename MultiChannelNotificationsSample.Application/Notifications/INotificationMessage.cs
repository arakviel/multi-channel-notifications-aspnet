using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Notifications;

/// <summary>
/// Базовий інтерфейс для всіх повідомлень нотифікацій
/// </summary>
public interface INotificationMessage
{
    /// <summary>
    /// Тема повідомлення
    /// </summary>
    string Subject { get; }

    /// <summary>
    /// Зміст повідомлення
    /// </summary>
    string Content { get; }

    /// <summary>
    /// Пріоритет нотифікації
    /// </summary>
    NotificationPriority Priority { get; }

    /// <summary>
    /// Канали, через які можна відправити це повідомлення
    /// </summary>
    List<string> Channels { get; }

    /// <summary>
    /// Додаткові дані для нотифікації
    /// </summary>
    Dictionary<string, object> Data { get; }

    /// <summary>
    /// Отримує список каналів для конкретного одержувача
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Список доступних каналів</returns>
    List<string> GetChannelsFor(INotifiable recipient);

    /// <summary>
    /// Генерує контент для email каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>HTML контент для email</returns>
    string ToEmail(INotifiable recipient);

    /// <summary>
    /// Генерує контент для SMS каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Текст для SMS</returns>
    string ToSms(INotifiable recipient);

    /// <summary>
    /// Генерує контент для Telegram каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Markdown контент для Telegram</returns>
    string ToTelegram(INotifiable recipient);

    /// <summary>
    /// Генерує дані для Push нотифікації
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Об'єкт з даними для push нотифікації</returns>
    object ToPush(INotifiable recipient);

    /// <summary>
    /// Генерує контент для Slack каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Контент для Slack</returns>
    string ToSlack(INotifiable recipient);
}

/// <summary>
/// Пріоритет нотифікації
/// </summary>
public enum NotificationPriority
{
    /// <summary>
    /// Низький пріоритет
    /// </summary>
    Low = 0,

    /// <summary>
    /// Нормальний пріоритет
    /// </summary>
    Normal = 1,

    /// <summary>
    /// Високий пріоритет
    /// </summary>
    High = 2,

    /// <summary>
    /// Критичний пріоритет
    /// </summary>
    Critical = 3
}
