using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при оновленні налаштувань нотифікацій користувача
/// </summary>
/// <param name="UserId">Ідентифікатор користувача</param>
/// <param name="Preferences">Нові налаштування нотифікацій</param>
public sealed record UserNotificationPreferencesUpdatedEvent(
    int UserId,
    NotificationPreferences Preferences) : DomainEvent;
