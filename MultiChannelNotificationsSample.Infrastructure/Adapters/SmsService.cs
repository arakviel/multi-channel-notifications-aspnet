using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Ports;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// SMS повідомлення
/// </summary>
public class SmsMessage
{
    /// <summary>
    /// Номер телефону одержувача
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Текст повідомлення
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Відправник (опціонально)
    /// </summary>
    public string? From { get; set; }
}

/// <summary>
/// Розширений інтерфейс для SMS сервісу
/// </summary>
public interface IAdvancedSmsService : ISmsService
{
    /// <summary>
    /// Відправляє SMS повідомлення з розширеними параметрами
    /// </summary>
    /// <param name="smsMessage">SMS повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Ідентифікатор відправленого повідомлення</returns>
    Task<string> SendAsync(SmsMessage smsMessage, CancellationToken cancellationToken = default);
}

/// <summary>
/// Реалізація SMS сервісу (заглушка для демонстрації)
/// </summary>
public sealed class SmsService : ISmsService, IAdvancedSmsService
{
    private readonly ILogger<SmsService> _logger;

    public SmsService(ILogger<SmsService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        try
        {
            var messageId = await SendAsync(new SmsMessage
            {
                PhoneNumber = phoneNumber,
                Message = message
            }, cancellationToken);

            return !string.IsNullOrEmpty(messageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні SMS на номер {PhoneNumber}", phoneNumber);
            return false;
        }
    }

    public async Task<string> SendAsync(SmsMessage smsMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Відправлення SMS на номер {PhoneNumber}", smsMessage.PhoneNumber);

            // Симуляція відправлення SMS
            await Task.Delay(150, cancellationToken);

            // Симуляція випадкової невдачі (15% шанс)
            if (Random.Shared.Next(1, 8) == 1)
            {
                _logger.LogWarning("Помилка при відправленні SMS на номер {PhoneNumber}", smsMessage.PhoneNumber);
                throw new InvalidOperationException("Помилка відправлення SMS");
            }

            var messageId = $"sms_{Guid.NewGuid():N}";
            _logger.LogInformation("SMS успішно відправлено на номер {PhoneNumber} з ID {MessageId}",
                smsMessage.PhoneNumber, messageId);

            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні SMS на номер {PhoneNumber}", smsMessage.PhoneNumber);
            throw;
        }
    }
}
