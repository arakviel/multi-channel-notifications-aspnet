using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;

namespace MultiChannelNotificationsSample.Domain.Repositories;

/// <summary>
/// Репозиторій для роботи з користувачами
/// </summary>
public interface IUserRepository : IRepository<User, UserId>
{
    /// <summary>
    /// Отримує користувача за email адресою
    /// </summary>
    /// <param name="email">Email адреса</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Користувач або null, якщо не знайдено</returns>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує користувачів за списком ідентифікаторів
    /// </summary>
    /// <param name="userIds">Список ідентифікаторів користувачів</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список користувачів</returns>
    Task<IEnumerable<User>> GetByIdsAsync(IEnumerable<UserId> userIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує активних користувачів
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список активних користувачів</returns>
    Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує користувачів, які зареєструвалися в певному діапазоні дат
    /// </summary>
    /// <param name="fromDate">Початкова дата</param>
    /// <param name="toDate">Кінцева дата</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список користувачів</returns>
    Task<IEnumerable<User>> GetRegisteredInDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Перевіряє, чи існує користувач з вказаним email
    /// </summary>
    /// <param name="email">Email адреса</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>True, якщо користувач існує</returns>
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує наступний доступний ідентифікатор користувача
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Наступний ідентифікатор</returns>
    Task<UserId> GetNextIdAsync(CancellationToken cancellationToken = default);
}
