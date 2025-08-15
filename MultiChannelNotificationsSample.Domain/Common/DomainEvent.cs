namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Базовий клас для всіх доменних подій
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <summary>
    /// Унікальний ідентифікатор події
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Час, коли подія відбулася
    /// </summary>
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
