using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using System.Collections.Concurrent;

namespace MultiChannelNotificationsSample.Infrastructure.BackgroundServices;

/// <summary>
/// Сервіс для роботи з чергою нотифікацій
/// </summary>
public sealed class NotificationQueueService : INotificationQueueService
{
    private readonly ConcurrentQueue<NotificationQueueItem> _queue = new();
    private readonly ILogger<NotificationQueueService> _logger;

    public NotificationQueueService(ILogger<NotificationQueueService> logger)
    {
        _logger = logger;
    }

    public async Task EnqueueNotificationAsync(INotificationMessage message, IEnumerable<INotifiable> recipients, CancellationToken cancellationToken = default)
    {
        foreach (var recipient in recipients)
        {
            await EnqueueNotificationAsync(message, recipient, cancellationToken);
        }
    }

    public Task EnqueueNotificationAsync(INotificationMessage message, INotifiable recipient, CancellationToken cancellationToken = default)
    {
        var queueItem = new NotificationQueueItem(
            message,
            recipient,
            DateTime.UtcNow);

        _queue.Enqueue(queueItem);

        _logger.LogInformation("Нотифікацію '{Subject}' додано до черги для користувача {UserId}",
            message.Subject, recipient.Id);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Отримує наступний елемент з черги
    /// </summary>
    /// <returns>Елемент черги або null, якщо черга порожня</returns>
    public NotificationQueueItem? DequeueNotification()
    {
        return _queue.TryDequeue(out var item) ? item : null;
    }

    /// <summary>
    /// Повертає елемент до черги (для повторної обробки)
    /// </summary>
    /// <param name="item">Елемент для повернення</param>
    /// <param name="retryDelay">Затримка перед повторною обробкою</param>
    public void RequeueNotification(NotificationQueueItem item, TimeSpan retryDelay)
    {
        var retryItem = item with 
        { 
            RetryCount = item.RetryCount + 1,
            ScheduledAt = DateTime.UtcNow.Add(retryDelay)
        };

        _queue.Enqueue(retryItem);

        _logger.LogWarning("Нотифікацію '{Subject}' повернено до черги для повторної обробки (спроба {RetryCount})",
            item.Message.Subject, retryItem.RetryCount);
    }

    /// <summary>
    /// Отримує кількість елементів у черзі
    /// </summary>
    public int QueueCount => _queue.Count;
}
