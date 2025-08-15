using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Ports;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// Повідомлення електронної пошти
/// </summary>
public class EmailMessage
{
    /// <summary>
    /// Адреса одержувача
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    /// Тема повідомлення
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// HTML тіло повідомлення
    /// </summary>
    public string HtmlBody { get; set; } = string.Empty;

    /// <summary>
    /// Текстове тіло повідомлення
    /// </summary>
    public string? TextBody { get; set; }

    /// <summary>
    /// Адреса відправника
    /// </summary>
    public string? From { get; set; }

    /// <summary>
    /// Ім'я відправника
    /// </summary>
    public string? FromName { get; set; }
}

/// <summary>
/// Розширений інтерфейс для сервісу електронної пошти
/// </summary>
public interface IAdvancedEmailService : IEmailService
{
    /// <summary>
    /// Відправляє email повідомлення з розширеними параметрами
    /// </summary>
    /// <param name="emailMessage">Повідомлення електронної пошти</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Ідентифікатор відправленого повідомлення</returns>
    Task<string> SendAsync(EmailMessage emailMessage, CancellationToken cancellationToken = default);
}

/// <summary>
/// Реалізація сервісу електронної пошти (заглушка для демонстрації)
/// </summary>
public sealed class EmailService : IEmailService, IAdvancedEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        try
        {
            var messageId = await SendAsync(new EmailMessage
            {
                To = to,
                Subject = subject,
                HtmlBody = body
            }, cancellationToken);

            return !string.IsNullOrEmpty(messageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні email до {To}", to);
            return false;
        }
    }

    public async Task<string> SendAsync(EmailMessage emailMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Відправлення email до {To} з темою '{Subject}'", emailMessage.To, emailMessage.Subject);

            // Симуляція відправлення email
            await Task.Delay(100, cancellationToken);

            // Симуляція випадкової невдачі (10% шанс)
            if (Random.Shared.Next(1, 11) == 1)
            {
                _logger.LogWarning("Помилка при відправленні email до {To}", emailMessage.To);
                throw new InvalidOperationException("Помилка відправлення email");
            }

            var messageId = $"email_{Guid.NewGuid():N}";
            _logger.LogInformation("Email успішно відправлено до {To} з ID {MessageId}", emailMessage.To, messageId);

            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні email до {To}", emailMessage.To);
            throw;
        }
    }
}
