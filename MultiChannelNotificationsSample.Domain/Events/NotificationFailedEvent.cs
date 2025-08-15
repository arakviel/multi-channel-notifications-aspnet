using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при невдалому відправленні повідомлення
/// </summary>
/// <param name="NotificationId">Ідентифікатор повідомлення</param>
/// <param name="Recipient">Одержувач повідомлення</param>
/// <param name="Reason">Причина невдачі</param>
public sealed record NotificationFailedEvent(
    NotificationId NotificationId,
    Recipient Recipient,
    string Reason) : DomainEvent;
