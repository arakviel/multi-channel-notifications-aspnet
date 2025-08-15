using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Notifications;

/// <summary>
/// Менеджер для управління нотифікаціями
/// </summary>
public interface INotificationManager
{
    /// <summary>
    /// Відправляє нотифікацію одному одержувачу
    /// </summary>
    /// <param name="message">Повідомлення</param>
    /// <param name="recipient">Одержувач</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Результати відправлення по каналах</returns>
    Task<Dictionary<string, NotificationResult>> SendAsync(INotificationMessage message, INotifiable recipient, CancellationToken cancellationToken = default);

    /// <summary>
    /// Відправляє нотифікацію кільком одержувачам
    /// </summary>
    /// <param name="message">Повідомлення</param>
    /// <param name="recipients">Список одержувачів</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Результати відправлення</returns>
    Task<Dictionary<INotifiable, Dictionary<string, NotificationResult>>> SendAsync(INotificationMessage message, IEnumerable<INotifiable> recipients, CancellationToken cancellationToken = default);

    /// <summary>
    /// Відправляє нотифікацію через конкретний канал
    /// </summary>
    /// <param name="message">Повідомлення</param>
    /// <param name="recipient">Одержувач</param>
    /// <param name="channelName">Назва каналу</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Результат відправлення</returns>
    Task<NotificationResult> SendViaChannelAsync(INotificationMessage message, INotifiable recipient, string channelName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує список доступних каналів
    /// </summary>
    /// <returns>Список назв каналів</returns>
    List<string> GetAvailableChannels();

    /// <summary>
    /// Перевіряє, чи доступний канал
    /// </summary>
    /// <param name="channelName">Назва каналу</param>
    /// <returns>True, якщо канал доступний</returns>
    bool IsChannelAvailable(string channelName);
}

/// <summary>
/// Інтерфейс для зберігання нотифікацій
/// </summary>
public interface INotificationStorage
{
    /// <summary>
    /// Зберігає результат відправлення нотифікації
    /// </summary>
    /// <param name="recipient">Одержувач</param>
    /// <param name="message">Повідомлення</param>
    /// <param name="channel">Канал</param>
    /// <param name="result">Результат відправлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task StoreNotificationResultAsync(INotifiable recipient, INotificationMessage message, string channel, NotificationResult result, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує історію нотифікацій для користувача
    /// </summary>
    /// <param name="recipientId">Ідентифікатор одержувача</param>
    /// <param name="page">Номер сторінки</param>
    /// <param name="pageSize">Розмір сторінки</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список нотифікацій</returns>
    Task<IEnumerable<StoredNotification>> GetNotificationHistoryAsync(int recipientId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Позначає нотифікацію як прочитану
    /// </summary>
    /// <param name="notificationId">Ідентифікатор нотифікації</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Збережена нотифікація
/// </summary>
public class StoredNotification
{
    /// <summary>
    /// Ідентифікатор нотифікації
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ідентифікатор одержувача
    /// </summary>
    public int RecipientId { get; set; }

    /// <summary>
    /// Тема повідомлення
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Зміст повідомлення
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Канал відправлення
    /// </summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>
    /// Пріоритет нотифікації
    /// </summary>
    public NotificationPriority Priority { get; set; }

    /// <summary>
    /// Чи була нотифікація успішно відправлена
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Повідомлення про помилку
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Час створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Час відправлення
    /// </summary>
    public DateTime? SentAt { get; set; }

    /// <summary>
    /// Чи прочитана нотифікація
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Час прочитання
    /// </summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// Додаткові дані
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();
}
