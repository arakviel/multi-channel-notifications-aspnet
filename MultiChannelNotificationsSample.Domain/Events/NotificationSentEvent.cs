using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при успішному відправленні повідомлення
/// </summary>
/// <param name="NotificationId">Ідентифікатор відправленого повідомлення</param>
/// <param name="Recipient">Одержувач повідомлення</param>
public sealed record NotificationSentEvent(
    NotificationId NotificationId,
    Recipient Recipient) : DomainEvent;
