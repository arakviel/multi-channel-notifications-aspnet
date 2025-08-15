namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Інтерфейс для всіх доменних подій.
/// Доменна подія представляє щось важливе, що сталося в домені.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Унікальний ідентифікатор події
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// Час, коли подія відбулася
    /// </summary>
    DateTime OccurredOn { get; }
}
