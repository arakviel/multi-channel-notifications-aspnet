namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Інтерфейс для Unit of Work паттерну.
/// Забезпечує транзакційність операцій та координацію між репозиторіями.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Зберігає всі зміни в рамках поточної транзакції
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Кількість збережених записів</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Починає нову транзакцію
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Підтверджує поточну транзакцію
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Відкочує поточну транзакцію
    /// </summary>
    /// <param name="cancellationToken">Токен скасування</param>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
