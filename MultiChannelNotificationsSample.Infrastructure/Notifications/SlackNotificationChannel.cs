using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Infrastructure.Adapters;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Канал нотифікацій через Slack
/// </summary>
public class SlackNotificationChannel : INotificationChannel
{
    public string Name => "slack";

    private readonly ISlackService _slackService;
    private readonly ILogger<SlackNotificationChannel> _logger;

    public SlackNotificationChannel(ISlackService slackService, ILogger<SlackNotificationChannel> logger)
    {
        _slackService = slackService;
        _logger = logger;
    }

    public bool CanHandle(INotifiable recipient, INotificationMessage message)
    {
        return !string.IsNullOrWhiteSpace(recipient.SlackUserId);
    }

    public async Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var slackContent = message.ToSlack(recipient);
            
            var slackMessage = new SlackMessage
            {
                Channel = recipient.SlackUserId!,
                Text = slackContent,
                Username = "Система Нотифікацій",
                IconEmoji = ":bell:",
                AdditionalParameters = message.Data
            };

            var messageId = await _slackService.SendMessageAsync(slackMessage, cancellationToken);

            return new NotificationResult
            {
                IsSuccess = true,
                ExternalId = messageId,
                SentAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["recipientSlackUserId"] = recipient.SlackUserId!,
                    ["provider"] = "slack",
                    ["username"] = "Система Нотифікацій"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка відправлення Slack нотифікації користувачу {UserId}", recipient.Id);

            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                SentAt = DateTime.UtcNow
            };
        }
    }
}
