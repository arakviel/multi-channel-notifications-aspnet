using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Application.Features.Users.Notifications;

/// <summary>
/// Обробник нотифікації про реєстрацію користувача
/// </summary>
public class UserRegisteredNotificationHandler : NotificationHandler<UserRegisteredNotification>
{
    private readonly IUserRepository _userRepository;

    public UserRegisteredNotificationHandler(
        INotificationQueueService queueService,
        IUserRepository userRepository,
        ILogger<UserRegisteredNotificationHandler> logger)
        : base(queueService, logger)
    {
        _userRepository = userRepository;
    }

    protected override async Task<IEnumerable<INotifiable>> GetRecipientsAsync(UserRegisteredNotification notification)
    {
        var user = await _userRepository.GetByIdAsync(notification.UserId);
        return user != null ? new[] { user } : Array.Empty<INotifiable>();
    }

    protected override async Task<INotificationMessage> CreateNotificationMessageAsync(UserRegisteredNotification notification)
    {
        await Task.CompletedTask;
        return new WelcomeNotificationMessage(notification.UserName, notification.RegisteredAt);
    }
}
