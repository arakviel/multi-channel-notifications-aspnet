using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Infrastructure.Adapters;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Канал push нотифікацій
/// </summary>
public class PushNotificationChannel : INotificationChannel
{
    public string Name => "push";

    private readonly IPushNotificationService _pushService;
    private readonly ILogger<PushNotificationChannel> _logger;

    public PushNotificationChannel(IPushNotificationService pushService, ILogger<PushNotificationChannel> logger)
    {
        _pushService = pushService;
        _logger = logger;
    }

    public bool CanHandle(INotifiable recipient, INotificationMessage message)
    {
        return !string.IsNullOrWhiteSpace(recipient.PushToken);
    }

    public async Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var pushData = message.ToPush(recipient);
            
            var pushMessage = new PushMessage
            {
                Token = recipient.PushToken!,
                Title = message.Subject,
                Body = message.Content,
                Data = message.Data,
                Priority = MapPushPriority(message.Priority)
            };

            // Якщо pushData є анонімним об'єктом з додатковими властивостями
            if (pushData is IDictionary<string, object> pushDict)
            {
                if (pushDict.TryGetValue("title", out var title))
                    pushMessage.Title = title.ToString() ?? pushMessage.Title;
                if (pushDict.TryGetValue("body", out var body))
                    pushMessage.Body = body.ToString() ?? pushMessage.Body;
                if (pushDict.TryGetValue("icon", out var icon))
                    pushMessage.Icon = icon.ToString();
                if (pushDict.TryGetValue("click_action", out var clickAction))
                    pushMessage.ClickAction = clickAction.ToString();
            }

            var messageId = await _pushService.SendAsync(pushMessage, cancellationToken);

            return new NotificationResult
            {
                IsSuccess = true,
                ExternalId = messageId,
                SentAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["token"] = recipient.PushToken!.Substring(0, Math.Min(10, recipient.PushToken!.Length)) + "...",
                    ["provider"] = "push",
                    ["platform"] = "fcm"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка відправлення Push нотифікації користувачу {UserId}", recipient.Id);

            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                SentAt = DateTime.UtcNow
            };
        }
    }

    private PushPriority MapPushPriority(NotificationPriority priority)
    {
        return priority switch
        {
            NotificationPriority.Critical => PushPriority.High,
            NotificationPriority.High => PushPriority.High,
            _ => PushPriority.Normal
        };
    }
}
