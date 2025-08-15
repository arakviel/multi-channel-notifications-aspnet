using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Domains.Notifications.Services;

/// <summary>
/// Сервіс для роботи з чергою нотифікацій
/// </summary>
public interface INotificationQueueService
{
    /// <summary>
    /// Додає нотифікацію до черги для фонової обробки
    /// </summary>
    /// <param name="message">Повідомлення нотифікації</param>
    /// <param name="recipients">Список одержувачів</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task EnqueueNotificationAsync(INotificationMessage message, IEnumerable<INotifiable> recipients, CancellationToken cancellationToken = default);

    /// <summary>
    /// Додає нотифікацію до черги для одного одержувача
    /// </summary>
    /// <param name="message">Повідомлення нотифікації</param>
    /// <param name="recipient">Одержувач</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task EnqueueNotificationAsync(INotificationMessage message, INotifiable recipient, CancellationToken cancellationToken = default);
}

/// <summary>
/// Елемент черги нотифікацій
/// </summary>
public sealed record NotificationQueueItem(
    INotificationMessage Message,
    INotifiable Recipient,
    DateTime EnqueuedAt,
    int RetryCount = 0,
    DateTime? ScheduledAt = null);

/// <summary>
/// Інтерфейс для обробки нотифікацій з черги
/// </summary>
public interface INotificationProcessor
{
    /// <summary>
    /// Обробляє елемент черги нотифікацій
    /// </summary>
    /// <param name="queueItem">Елемент черги</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>True, якщо обробка успішна</returns>
    Task<bool> ProcessNotificationAsync(NotificationQueueItem queueItem, CancellationToken cancellationToken = default);
}
