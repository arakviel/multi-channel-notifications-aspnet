namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Базовий інтерфейс для всіх репозиторіїв в домені.
/// Репозиторій забезпечує абстракцію для доступу до даних.
/// </summary>
/// <typeparam name="TEntity">Тип сутності</typeparam>
/// <typeparam name="TId">Тип ідентифікатора сутності</typeparam>
public interface IRepository<TEntity, in TId>
    where TEntity : AggregateRoot<TId>
    where TId : notnull
{
    /// <summary>
    /// Отримує сутність за її ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор сутності</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Сутність або null, якщо не знайдено</returns>
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отримує всі сутності
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Список всіх сутностей</returns>
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Додає нову сутність
    /// </summary>
    /// <param name="entity">Сутність для додавання</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Оновлює існуючу сутність
    /// </summary>
    /// <param name="entity">Сутність для оновлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Видаляє сутність
    /// </summary>
    /// <param name="entity">Сутність для видалення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Перевіряє, чи існує сутність з вказаним ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор сутності</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>True, якщо сутність існує</returns>
    Task<bool> ExistsAsync(TId id, CancellationToken cancellationToken = default);
}
