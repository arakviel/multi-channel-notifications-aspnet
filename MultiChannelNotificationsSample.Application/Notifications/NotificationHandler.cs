using MediatR;
using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Notifications;

/// <summary>
/// Базовий обробник нотифікацій для MediatR
/// </summary>
/// <typeparam name="TNotification">Тип нотифікації</typeparam>
public abstract class NotificationHandler<TNotification> : INotificationHandler<TNotification>
    where TNotification : INotification
{
    protected readonly INotificationQueueService _queueService;
    protected readonly ILogger _logger;

    protected NotificationHandler(INotificationQueueService queueService, ILogger logger)
    {
        _queueService = queueService;
        _logger = logger;
    }

    public async Task Handle(TNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Обробка нотифікації {NotificationType}", typeof(TNotification).Name);

            var recipients = await GetRecipientsAsync(notification);
            var notificationMessage = await CreateNotificationMessageAsync(notification);

            if (!recipients.Any())
            {
                _logger.LogWarning("Не знайдено одержувачів для нотифікації {NotificationType}", typeof(TNotification).Name);
                return;
            }

            // Додаємо нотифікації до черги для фонової обробки
            await _queueService.EnqueueNotificationAsync(notificationMessage, recipients, cancellationToken);

            _logger.LogInformation("Нотифікація {NotificationType} додана до черги для {TotalRecipients} одержувачів",
                typeof(TNotification).Name, recipients.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при обробці нотифікації {NotificationType}", typeof(TNotification).Name);
        }
    }

    /// <summary>
    /// Отримує список одержувачів для нотифікації
    /// </summary>
    /// <param name="notification">Нотифікація</param>
    /// <returns>Список одержувачів</returns>
    protected abstract Task<IEnumerable<INotifiable>> GetRecipientsAsync(TNotification notification);

    /// <summary>
    /// Створює повідомлення нотифікації
    /// </summary>
    /// <param name="notification">Нотифікація</param>
    /// <returns>Повідомлення нотифікації</returns>
    protected abstract Task<INotificationMessage> CreateNotificationMessageAsync(TNotification notification);
}
