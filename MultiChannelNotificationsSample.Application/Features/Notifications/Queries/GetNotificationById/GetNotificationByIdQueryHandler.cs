using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.DTOs;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetNotificationById;

/// <summary>
/// Обробник запиту для отримання повідомлення за ідентифікатором
/// </summary>
public sealed class GetNotificationByIdQueryHandler : IQueryHandler<GetNotificationByIdQuery, Result<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetNotificationByIdQueryHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<Result<NotificationDto>> Handle(GetNotificationByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var notificationId = NotificationId.From(request.Id);
            var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);

            if (notification is null)
            {
                return Result.Failure<NotificationDto>("Повідомлення не знайдено");
            }

            var notificationDto = new NotificationDto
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
            };

            return Result.Success(notificationDto);
        }
        catch (Exception ex)
        {
            return Result.Failure<NotificationDto>($"Помилка при отриманні повідомлення: {ex.Message}");
        }
    }
}
