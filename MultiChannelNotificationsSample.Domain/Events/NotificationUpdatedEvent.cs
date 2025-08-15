using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при оновленні повідомлення
/// </summary>
/// <param name="NotificationId">Ідентифікатор оновленого повідомлення</param>
/// <param name="Title">Новий заголовок повідомлення</param>
/// <param name="Content">Новий зміст повідомлення</param>
public sealed record NotificationUpdatedEvent(
    NotificationId NotificationId,
    string Title,
    string Content) : DomainEvent;
