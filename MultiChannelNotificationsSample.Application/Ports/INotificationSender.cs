using MultiChannelNotificationsSample.Domain.Entities;

namespace MultiChannelNotificationsSample.Application.Ports;

/// <summary>
/// Порт для відправлення повідомлень
/// </summary>
public interface INotificationSender
{
    /// <summary>
    /// Відправляє повідомлення
    /// </summary>
    /// <param name="notification">Повідомлення для відправлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>True, якщо повідомлення успішно відправлено</returns>
    Task<bool> SendAsync(NotificationRequest notification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Перевіряє, чи підтримується відправлення для даного типу повідомлення
    /// </summary>
    /// <param name="notification">Повідомлення для перевірки</param>
    /// <returns>True, якщо відправлення підтримується</returns>
    bool CanSend(NotificationRequest notification);
}
