using MultiChannelNotificationsSample.Application.Ports;
using MultiChannelNotificationsSample.Domain.Entities;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// Адаптер для відправлення повідомлень через SMS
/// </summary>
public sealed class SmsNotificationSender : INotificationSender
{
    private readonly ISmsService _smsService;

    public SmsNotificationSender(ISmsService smsService)
    {
        _smsService = smsService;
    }

    public async Task<bool> SendAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(notification.Recipient.PhoneNumber))
        {
            return false;
        }

        var message = $"{notification.Title}\n\n{notification.Content}";
        
        return await _smsService.SendSmsAsync(
            notification.Recipient.PhoneNumber,
            message,
            cancellationToken);
    }

    public bool CanSend(Notification notification)
    {
        // SMS відправник може відправляти тільки повідомлення з номером телефону
        return !string.IsNullOrWhiteSpace(notification.Recipient.PhoneNumber);
    }
}
