using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.DTOs;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Commands.CreateNotification;

/// <summary>
/// Обробник команди створення повідомлення
/// </summary>
public sealed class CreateNotificationCommandHandler : ICommandHandler<CreateNotificationCommand, Result<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateNotificationCommandHandler(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<NotificationDto>> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Створюємо одержувача
            var recipient = Recipient.Create(
                request.RecipientEmail,
                request.RecipientName,
                request.RecipientPhoneNumber);

            // Створюємо повідомлення
            var notification = NotificationRequest.Create(
                request.Title,
                request.Content,
                recipient);

            // Зберігаємо повідомлення
            await _notificationRepository.AddAsync(notification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Створюємо DTO для відповіді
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
        catch (ArgumentException ex)
        {
            return Result.Failure<NotificationDto>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<NotificationDto>($"Помилка при створенні повідомлення: {ex.Message}");
        }
    }
}
