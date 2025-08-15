using Microsoft.Extensions.Logging;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// Telegram повідомлення
/// </summary>
public class TelegramMessage
{
    /// <summary>
    /// Chat ID одержувача
    /// </summary>
    public string ChatId { get; set; } = string.Empty;

    /// <summary>
    /// Текст повідомлення
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Режим парсингу (Markdown, HTML)
    /// </summary>
    public string? ParseMode { get; set; }

    /// <summary>
    /// Додаткові параметри
    /// </summary>
    public Dictionary<string, object> AdditionalParameters { get; set; } = new();
}

/// <summary>
/// Інтерфейс для Telegram Bot сервісу
/// </summary>
public interface ITelegramBotService
{
    /// <summary>
    /// Відправляє повідомлення через Telegram Bot
    /// </summary>
    /// <param name="telegramMessage">Telegram повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Ідентифікатор відправленого повідомлення</returns>
    Task<string> SendMessageAsync(TelegramMessage telegramMessage, CancellationToken cancellationToken = default);
}

/// <summary>
/// Реалізація Telegram Bot сервісу (заглушка для демонстрації)
/// </summary>
public sealed class TelegramBotService : ITelegramBotService
{
    private readonly ILogger<TelegramBotService> _logger;

    public TelegramBotService(ILogger<TelegramBotService> logger)
    {
        _logger = logger;
    }

    public async Task<string> SendMessageAsync(TelegramMessage telegramMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Відправлення Telegram повідомлення до чату {ChatId}", telegramMessage.ChatId);

            // Симуляція відправлення через Telegram Bot API
            await Task.Delay(200, cancellationToken);

            // Симуляція випадкової невдачі (8% шанс)
            if (Random.Shared.Next(1, 13) == 1)
            {
                _logger.LogWarning("Помилка при відправленні Telegram повідомлення до чату {ChatId}", telegramMessage.ChatId);
                throw new InvalidOperationException("Помилка відправлення Telegram повідомлення");
            }

            var messageId = $"telegram_{Guid.NewGuid():N}";
            _logger.LogInformation("Telegram повідомлення успішно відправлено до чату {ChatId} з ID {MessageId}", 
                telegramMessage.ChatId, messageId);
            
            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні Telegram повідомлення до чату {ChatId}", telegramMessage.ChatId);
            throw;
        }
    }
}
