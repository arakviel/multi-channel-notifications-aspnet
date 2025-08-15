using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Notifications;

/// <summary>
/// Інтерфейс для каналу нотифікацій
/// </summary>
public interface INotificationChannel
{
    /// <summary>
    /// Назва каналу
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Перевіряє, чи може канал обробити повідомлення для даного одержувача
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <param name="message">Повідомлення</param>
    /// <returns>True, якщо канал може обробити повідомлення</returns>
    bool CanHandle(INotifiable recipient, INotificationMessage message);

    /// <summary>
    /// Відправляє повідомлення через канал
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <param name="message">Повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Результат відправлення</returns>
    Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default);
}

/// <summary>
/// Результат відправлення нотифікації
/// </summary>
public class NotificationResult
{
    /// <summary>
    /// Чи була нотифікація успішно відправлена
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Зовнішній ідентифікатор повідомлення (від провайдера)
    /// </summary>
    public string? ExternalId { get; set; }

    /// <summary>
    /// Повідомлення про помилку (якщо є)
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Час відправлення
    /// </summary>
    public DateTime SentAt { get; set; }

    /// <summary>
    /// Додаткові метадані
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}
