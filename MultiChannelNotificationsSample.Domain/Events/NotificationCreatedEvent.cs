using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при створенні нового повідомлення
/// </summary>
/// <param name="NotificationId">Ідентифікатор створеного повідомлення</param>
/// <param name="Title">Заголовок повідомлення</param>
/// <param name="Recipient">Одержувач повідомлення</param>
public sealed record NotificationCreatedEvent(
    NotificationId NotificationId,
    string Title,
    Recipient Recipient) : DomainEvent;
