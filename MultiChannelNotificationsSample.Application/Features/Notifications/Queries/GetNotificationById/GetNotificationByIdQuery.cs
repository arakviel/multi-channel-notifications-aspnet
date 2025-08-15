using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.DTOs;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetNotificationById;

/// <summary>
/// Запит для отримання повідомлення за ідентифікатором
/// </summary>
/// <param name="Id">Ідентифікатор повідомлення</param>
public sealed record GetNotificationByIdQuery(Guid Id) : IQuery<Result<NotificationDto>>;
