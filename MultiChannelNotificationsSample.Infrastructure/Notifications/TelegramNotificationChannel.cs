using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Infrastructure.Adapters;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Канал нотифікацій через Telegram
/// </summary>
public class TelegramNotificationChannel : INotificationChannel
{
    public string Name => "telegram";

    private readonly ITelegramBotService _telegramService;
    private readonly ILogger<TelegramNotificationChannel> _logger;

    public TelegramNotificationChannel(ITelegramBotService telegramService, ILogger<TelegramNotificationChannel> logger)
    {
        _telegramService = telegramService;
        _logger = logger;
    }

    public bool CanHandle(INotifiable recipient, INotificationMessage message)
    {
        return !string.IsNullOrWhiteSpace(recipient.TelegramChatId);
    }

    public async Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var telegramContent = message.ToTelegram(recipient);
            
            var telegramMessage = new TelegramMessage
            {
                ChatId = recipient.TelegramChatId!,
                Text = telegramContent,
                ParseMode = "Markdown",
                AdditionalParameters = message.Data
            };

            var messageId = await _telegramService.SendMessageAsync(telegramMessage, cancellationToken);

            return new NotificationResult
            {
                IsSuccess = true,
                ExternalId = messageId,
                SentAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["recipientChatId"] = recipient.TelegramChatId!,
                    ["provider"] = "telegram",
                    ["parseMode"] = "Markdown"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка відправлення Telegram нотифікації користувачу {UserId}", recipient.Id);

            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                SentAt = DateTime.UtcNow
            };
        }
    }
}
