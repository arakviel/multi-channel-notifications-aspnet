using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Notifications;

/// <summary>
/// Базовий клас для всіх нотифікацій
/// </summary>
public abstract class BaseNotification : INotificationMessage
{
    /// <summary>
    /// Тема повідомлення
    /// </summary>
    public abstract string Subject { get; }

    /// <summary>
    /// Зміст повідомлення
    /// </summary>
    public abstract string Content { get; }

    /// <summary>
    /// Пріоритет нотифікації
    /// </summary>
    public virtual NotificationPriority Priority => NotificationPriority.Normal;

    /// <summary>
    /// Канали, через які можна відправити це повідомлення
    /// </summary>
    public virtual List<string> Channels => new() { "email", "database" };

    /// <summary>
    /// Додаткові дані для нотифікації
    /// </summary>
    public virtual Dictionary<string, object> Data => new();

    /// <summary>
    /// Отримує список каналів для конкретного одержувача
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Список доступних каналів</returns>
    public virtual List<string> GetChannelsFor(INotifiable recipient)
    {
        var availableChannels = new List<string>();

        foreach (var channel in Channels)
        {
            var canUseChannel = channel switch
            {
                "email" => !string.IsNullOrWhiteSpace(recipient.Email),
                "sms" => !string.IsNullOrWhiteSpace(recipient.PhoneNumber),
                "telegram" => !string.IsNullOrWhiteSpace(recipient.TelegramChatId),
                "push" => !string.IsNullOrWhiteSpace(recipient.PushToken),
                "slack" => !string.IsNullOrWhiteSpace(recipient.SlackUserId),
                "database" => true, // Database канал завжди доступний
                _ => false
            };

            if (canUseChannel && recipient.NotificationPreferences.EnabledChannels.Contains(channel))
            {
                availableChannels.Add(channel);
            }
        }

        return availableChannels;
    }

    /// <summary>
    /// Генерує контент для email каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>HTML контент для email</returns>
    public virtual string ToEmail(INotifiable recipient)
    {
        return $@"
            <html>
            <body>
                <h2>{Subject}</h2>
                <p>Вітаємо, {recipient.Name}!</p>
                <p>{Content}</p>
                <br>
                <p>З найкращими побажаннями,<br>Команда розробки</p>
            </body>
            </html>";
    }

    /// <summary>
    /// Генерує контент для SMS каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Текст для SMS</returns>
    public virtual string ToSms(INotifiable recipient)
    {
        var shortContent = Content.Length > 100 ? Content.Substring(0, 97) + "..." : Content;
        return $"{Subject}: {shortContent}";
    }

    /// <summary>
    /// Генерує контент для Telegram каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Markdown контент для Telegram</returns>
    public virtual string ToTelegram(INotifiable recipient)
    {
        return $"*{Subject}*\n\nВітаємо, {recipient.Name}!\n\n{Content}";
    }

    /// <summary>
    /// Генерує дані для Push нотифікації
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Об'єкт з даними для push нотифікації</returns>
    public virtual object ToPush(INotifiable recipient)
    {
        return new
        {
            title = Subject,
            body = Content.Length > 100 ? Content.Substring(0, 97) + "..." : Content,
            icon = "default_icon",
            click_action = "OPEN_APP",
            data = Data
        };
    }

    /// <summary>
    /// Генерує контент для Slack каналу
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <returns>Контент для Slack</returns>
    public virtual string ToSlack(INotifiable recipient)
    {
        return $"*{Subject}*\n\nВітаємо, {recipient.Name}!\n\n{Content}";
    }
}
