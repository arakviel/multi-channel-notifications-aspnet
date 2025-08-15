using MediatR;

namespace MultiChannelNotificationsSample.Application.Features.Users.Notifications;

/// <summary>
/// Нотифікація про реєстрацію користувача
/// </summary>
public class UserRegisteredNotification : INotification
{
    /// <summary>
    /// Ідентифікатор користувача
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Ім'я користувача
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Email користувача
    /// </summary>
    public string UserEmail { get; set; } = string.Empty;

    /// <summary>
    /// Дата реєстрації
    /// </summary>
    public DateTime RegisteredAt { get; set; }
}
