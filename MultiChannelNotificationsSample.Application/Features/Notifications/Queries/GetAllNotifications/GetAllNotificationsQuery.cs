using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.DTOs;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetAllNotifications;

/// <summary>
/// Запит для отримання всіх повідомлень
/// </summary>
public sealed record GetAllNotificationsQuery : IQuery<Result<IEnumerable<NotificationDto>>>;
