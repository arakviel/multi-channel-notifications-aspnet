using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Domain.Repositories;

/// <summary>
/// Репозиторій для роботи з запитами на нотифікації
/// </summary>
public interface INotificationRepository : IRepository<NotificationRequest, NotificationId>
{
    /// <summary>
    /// Отримує повідомлення за статусом
    /// </summary>
    /// <param name="status">Статус повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список повідомлень з вказаним статусом</returns>
    Task<IEnumerable<NotificationRequest>> GetByStatusAsync(NotificationStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує повідомлення для конкретного одержувача
    /// </summary>
    /// <param name="recipientEmail">Email одержувача</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список повідомлень для одержувача</returns>
    Task<IEnumerable<NotificationRequest>> GetByRecipientEmailAsync(string recipientEmail, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує повідомлення, створені в певному діапазоні дат
    /// </summary>
    /// <param name="fromDate">Початкова дата</param>
    /// <param name="toDate">Кінцева дата</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список повідомлень у вказаному діапазоні</returns>
    Task<IEnumerable<NotificationRequest>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує кількість повідомлень за статусом
    /// </summary>
    /// <param name="status">Статус повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Кількість повідомлень</returns>
    Task<int> GetCountByStatusAsync(NotificationStatus status, CancellationToken cancellationToken = default);
}
