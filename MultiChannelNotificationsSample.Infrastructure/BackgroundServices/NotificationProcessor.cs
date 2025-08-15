using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Notifications;

namespace MultiChannelNotificationsSample.Infrastructure.BackgroundServices;

/// <summary>
/// Процесор для обробки нотифікацій з черги
/// </summary>
public sealed class NotificationProcessor : INotificationProcessor
{
    private readonly INotificationManager _notificationManager;
    private readonly ILogger<NotificationProcessor> _logger;

    public NotificationProcessor(
        INotificationManager notificationManager,
        ILogger<NotificationProcessor> logger)
    {
        _notificationManager = notificationManager;
        _logger = logger;
    }

    public async Task<bool> ProcessNotificationAsync(NotificationQueueItem queueItem, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Обробка нотифікації '{Subject}' для користувача {UserId}",
                queueItem.Message.Subject, queueItem.Recipient.Id);

            var results = await _notificationManager.SendAsync(queueItem.Message, queueItem.Recipient, cancellationToken);

            // Перевіряємо, чи хоча б один канал відправив успішно
            var hasSuccess = results.Values.Any(r => r.IsSuccess);

            if (hasSuccess)
            {
                var successfulChannels = results.Where(kvp => kvp.Value.IsSuccess).Select(kvp => kvp.Key);
                var failedChannels = results.Where(kvp => !kvp.Value.IsSuccess).Select(kvp => kvp.Key);

                _logger.LogInformation("Нотифікацію '{Subject}' успішно відправлено користувачу {UserId}. " +
                    "Успішні канали: {SuccessfulChannels}. Невдалі канали: {FailedChannels}",
                    queueItem.Message.Subject, queueItem.Recipient.Id,
                    string.Join(", ", successfulChannels), string.Join(", ", failedChannels));

                return true;
            }
            else
            {
                var errors = results.Values.Where(r => !string.IsNullOrEmpty(r.ErrorMessage))
                    .Select(r => r.ErrorMessage);

                _logger.LogWarning("Не вдалося відправити нотифікацію '{Subject}' користувачу {UserId}. " +
                    "Помилки: {Errors}",
                    queueItem.Message.Subject, queueItem.Recipient.Id, string.Join("; ", errors));

                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при обробці нотифікації '{Subject}' для користувача {UserId}",
                queueItem.Message.Subject, queueItem.Recipient.Id);

            return false;
        }
    }
}
