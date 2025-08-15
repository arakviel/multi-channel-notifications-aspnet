using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.DTOs;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetAllNotifications;

/// <summary>
/// Обробник запиту для отримання всіх повідомлень
/// </summary>
public sealed class GetAllNotificationsQueryHandler : IQueryHandler<GetAllNotificationsQuery, Result<IEnumerable<NotificationDto>>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetAllNotificationsQueryHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<Result<IEnumerable<NotificationDto>>> Handle(GetAllNotificationsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var notifications = await _notificationRepository.GetAllAsync(cancellationToken);

            var notificationDtos = notifications.Select(notification => new NotificationDto
            {
                Id = notification.Id.Value,
                Title = notification.Title,
                Content = notification.Content,
                Recipient = new RecipientDto
                {
                    Email = notification.Recipient.Email,
                    Name = notification.Recipient.Name,
                    PhoneNumber = notification.Recipient.PhoneNumber
                },
                Status = notification.Status,
                CreatedAt = notification.CreatedAt,
                SentAt = notification.SentAt
            });

            return Result.Success(notificationDtos);
        }
        catch (Exception ex)
        {
            return Result.Failure<IEnumerable<NotificationDto>>($"Помилка при отриманні повідомлень: {ex.Message}");
        }
    }
}
