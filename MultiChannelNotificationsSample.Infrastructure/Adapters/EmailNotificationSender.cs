using MultiChannelNotificationsSample.Application.Ports;
using MultiChannelNotificationsSample.Domain.Entities;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// Адаптер для відправлення повідомлень через email
/// </summary>
public sealed class EmailNotificationSender : INotificationSender
{
    private readonly IEmailService _emailService;

    public EmailNotificationSender(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task<bool> SendAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        return await _emailService.SendEmailAsync(
            notification.Recipient.Email,
            notification.Title,
            notification.Content,
            cancellationToken);
    }

    public bool CanSend(Notification notification)
    {
        // Email відправник може відправляти всі повідомлення, які мають email одержувача
        return !string.IsNullOrWhiteSpace(notification.Recipient.Email);
    }
}
