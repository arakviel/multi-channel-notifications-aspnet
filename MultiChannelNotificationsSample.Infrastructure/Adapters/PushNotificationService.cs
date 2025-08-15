using Microsoft.Extensions.Logging;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// Push повідомлення
/// </summary>
public class PushMessage
{
    /// <summary>
    /// Токен пристрою
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Заголовок повідомлення
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Тіло повідомлення
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Іконка
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Дія при натисканні
    /// </summary>
    public string? ClickAction { get; set; }

    /// <summary>
    /// Пріоритет push повідомлення
    /// </summary>
    public PushPriority Priority { get; set; } = PushPriority.Normal;

    /// <summary>
    /// Додаткові дані
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();
}

/// <summary>
/// Пріоритет push повідомлення
/// </summary>
public enum PushPriority
{
    /// <summary>
    /// Нормальний пріоритет
    /// </summary>
    Normal = 0,

    /// <summary>
    /// Високий пріоритет
    /// </summary>
    High = 1
}

/// <summary>
/// Інтерфейс для Push Notification сервісу
/// </summary>
public interface IPushNotificationService
{
    /// <summary>
    /// Відправляє push повідомлення
    /// </summary>
    /// <param name="pushMessage">Push повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Ідентифікатор відправленого повідомлення</returns>
    Task<string> SendAsync(PushMessage pushMessage, CancellationToken cancellationToken = default);
}

/// <summary>
/// Реалізація Push Notification сервісу (заглушка для демонстрації)
/// </summary>
public sealed class PushNotificationService : IPushNotificationService
{
    private readonly ILogger<PushNotificationService> _logger;

    public PushNotificationService(ILogger<PushNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task<string> SendAsync(PushMessage pushMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            var maskedToken = pushMessage.Token.Length > 10 
                ? pushMessage.Token.Substring(0, 10) + "..." 
                : pushMessage.Token;
                
            _logger.LogInformation("Відправлення Push повідомлення на токен {Token}", maskedToken);

            // Симуляція відправлення через FCM/APNS
            await Task.Delay(180, cancellationToken);

            // Симуляція випадкової невдачі (12% шанс)
            if (Random.Shared.Next(1, 9) == 1)
            {
                _logger.LogWarning("Помилка при відправленні Push повідомлення на токен {Token}", maskedToken);
                throw new InvalidOperationException("Помилка відправлення Push повідомлення");
            }

            var messageId = $"push_{Guid.NewGuid():N}";
            _logger.LogInformation("Push повідомлення успішно відправлено на токен {Token} з ID {MessageId}", 
                maskedToken, messageId);
            
            return messageId;
        }
        catch (Exception ex)
        {
            var maskedToken = pushMessage.Token.Length > 10 
                ? pushMessage.Token.Substring(0, 10) + "..." 
                : pushMessage.Token;
                
            _logger.LogError(ex, "Виняток при відправленні Push повідомлення на токен {Token}", maskedToken);
            throw;
        }
    }
}
