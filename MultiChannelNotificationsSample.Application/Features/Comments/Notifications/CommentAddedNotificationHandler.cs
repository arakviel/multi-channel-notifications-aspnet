using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Application.Features.Comments.Notifications;

/// <summary>
/// Обробник нотифікації про додавання коментаря
/// </summary>
public class CommentAddedNotificationHandler : NotificationHandler<CommentAddedNotification>
{
    private readonly IUserRepository _userRepository;

    public CommentAddedNotificationHandler(
        INotificationQueueService queueService,
        IUserRepository userRepository,
        ILogger<CommentAddedNotificationHandler> logger)
        : base(queueService, logger)
    {
        _userRepository = userRepository;
    }

    protected override async Task<IEnumerable<INotifiable>> GetRecipientsAsync(CommentAddedNotification notification)
    {
        // Відправляємо нотифікацію власнику поста
        var postOwner = await _userRepository.GetByIdAsync(notification.PostOwnerId);
        return postOwner != null ? new[] { postOwner } : Array.Empty<INotifiable>();
    }

    protected override async Task<INotificationMessage> CreateNotificationMessageAsync(CommentAddedNotification notification)
    {
        await Task.CompletedTask;
        return new NewCommentMessage(
            notification.AuthorName,
            notification.CommentText,
            notification.PostId,
            notification.PostTitle,
            notification.CreatedAt);
    }
}
