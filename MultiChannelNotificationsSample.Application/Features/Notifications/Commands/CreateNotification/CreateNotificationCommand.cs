using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.DTOs;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Commands.CreateNotification;

/// <summary>
/// Команда для створення нового повідомлення
/// </summary>
/// <param name="Title">Заголовок повідомлення</param>
/// <param name="Content">Зміст повідомлення</param>
/// <param name="RecipientEmail">Email одержувача</param>
/// <param name="RecipientName">Ім'я одержувача</param>
/// <param name="RecipientPhoneNumber">Номер телефону одержувача (опціонально)</param>
public sealed record CreateNotificationCommand(
    string Title,
    string Content,
    string RecipientEmail,
    string RecipientName,
    string? RecipientPhoneNumber = null) : ICommand<Result<NotificationDto>>;
