using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Infrastructure.Adapters;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Канал нотифікацій через електронну пошту
/// </summary>
public class EmailNotificationChannel : INotificationChannel
{
    public string Name => "email";

    private readonly IAdvancedEmailService _emailService;
    private readonly ILogger<EmailNotificationChannel> _logger;

    public EmailNotificationChannel(IAdvancedEmailService emailService, ILogger<EmailNotificationChannel> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public bool CanHandle(INotifiable recipient, INotificationMessage message)
    {
        return !string.IsNullOrWhiteSpace(recipient.Email);
    }

    public async Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var emailContent = message.ToEmail(recipient);
            
            var emailMessage = new EmailMessage
            {
                To = recipient.Email!,
                Subject = message.Subject,
                HtmlBody = emailContent,
                From = "noreply@notifications.com",
                FromName = "Система Нотифікацій"
            };

            var messageId = await _emailService.SendAsync(emailMessage, cancellationToken);

            return new NotificationResult
            {
                IsSuccess = true,
                ExternalId = messageId,
                SentAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["recipientEmail"] = recipient.Email!,
                    ["provider"] = "email"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка відправлення email нотифікації користувачу {UserId}", recipient.Id);

            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                SentAt = DateTime.UtcNow
            };
        }
    }
}
