using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Infrastructure.Adapters;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Канал нотифікацій через SMS
/// </summary>
public class SmsNotificationChannel : INotificationChannel
{
    public string Name => "sms";

    private readonly IAdvancedSmsService _smsService;
    private readonly ILogger<SmsNotificationChannel> _logger;

    public SmsNotificationChannel(IAdvancedSmsService smsService, ILogger<SmsNotificationChannel> logger)
    {
        _smsService = smsService;
        _logger = logger;
    }

    public bool CanHandle(INotifiable recipient, INotificationMessage message)
    {
        return !string.IsNullOrWhiteSpace(recipient.PhoneNumber);
    }

    public async Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var smsContent = message.ToSms(recipient);
            
            var smsMessage = new SmsMessage
            {
                PhoneNumber = recipient.PhoneNumber!,
                Message = smsContent,
                From = "Notifications"
            };

            var messageId = await _smsService.SendAsync(smsMessage, cancellationToken);

            return new NotificationResult
            {
                IsSuccess = true,
                ExternalId = messageId,
                SentAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["recipientPhoneNumber"] = recipient.PhoneNumber!,
                    ["provider"] = "sms"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка відправлення SMS нотифікації користувачу {UserId}", recipient.Id);

            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                SentAt = DateTime.UtcNow
            };
        }
    }
}
