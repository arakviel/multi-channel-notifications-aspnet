using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при активації користувача
/// </summary>
/// <param name="UserId">Ідентифікатор користувача</param>
/// <param name="UserName">Ім'я користувача</param>
public sealed record UserActivatedEvent(
    int UserId,
    string UserName) : DomainEvent;
