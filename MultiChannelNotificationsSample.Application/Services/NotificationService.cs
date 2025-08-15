using MultiChannelNotificationsSample.Application.Ports;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Application.Services;

/// <summary>
/// Сервіс для роботи з повідомленнями
/// </summary>
public class NotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<INotificationSender> _notificationSenders;

    public NotificationService(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork,
        IEnumerable<INotificationSender> notificationSenders)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
        _notificationSenders = notificationSenders;
    }

    /// <summary>
    /// Відправляє всі повідомлення зі статусом "Очікує"
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Кількість успішно відправлених повідомлень</returns>
    public async Task<int> SendPendingNotificationsAsync(CancellationToken cancellationToken = default)
    {
        var pendingNotifications = await _notificationRepository
            .GetByStatusAsync(NotificationStatus.Pending, cancellationToken);

        var sentCount = 0;

        foreach (var notification in pendingNotifications)
        {
            var sender = _notificationSenders.FirstOrDefault(s => s.CanSend(notification));
            
            if (sender is null)
            {
                notification.MarkAsFailed("Не знайдено підходящий відправник для повідомлення");
                await _notificationRepository.UpdateAsync(notification, cancellationToken);
                continue;
            }

            try
            {
                var success = await sender.SendAsync(notification, cancellationToken);
                
                if (success)
                {
                    notification.MarkAsSent();
                    sentCount++;
                }
                else
                {
                    notification.MarkAsFailed("Помилка при відправленні повідомлення");
                }

                await _notificationRepository.UpdateAsync(notification, cancellationToken);
            }
            catch (Exception ex)
            {
                notification.MarkAsFailed($"Виняток при відправленні: {ex.Message}");
                await _notificationRepository.UpdateAsync(notification, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return sentCount;
    }

    /// <summary>
    /// Отримує статистику повідомлень
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Статистика повідомлень</returns>
    public async Task<NotificationStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var pendingCount = await _notificationRepository.GetCountByStatusAsync(NotificationStatus.Pending, cancellationToken);
        var sentCount = await _notificationRepository.GetCountByStatusAsync(NotificationStatus.Sent, cancellationToken);
        var failedCount = await _notificationRepository.GetCountByStatusAsync(NotificationStatus.Failed, cancellationToken);

        return new NotificationStatistics
        {
            PendingCount = pendingCount,
            SentCount = sentCount,
            FailedCount = failedCount,
            TotalCount = pendingCount + sentCount + failedCount
        };
    }
}

/// <summary>
/// Статистика повідомлень
/// </summary>
public sealed record NotificationStatistics
{
    /// <summary>
    /// Кількість повідомлень, що очікують відправлення
    /// </summary>
    public int PendingCount { get; init; }

    /// <summary>
    /// Кількість відправлених повідомлень
    /// </summary>
    public int SentCount { get; init; }

    /// <summary>
    /// Кількість невдалих повідомлень
    /// </summary>
    public int FailedCount { get; init; }

    /// <summary>
    /// Загальна кількість повідомлень
    /// </summary>
    public int TotalCount { get; init; }
}
