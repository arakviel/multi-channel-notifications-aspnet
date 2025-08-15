using Microsoft.Extensions.Logging;

namespace MultiChannelNotificationsSample.Infrastructure.Adapters;

/// <summary>
/// Slack повідомлення
/// </summary>
public class SlackMessage
{
    /// <summary>
    /// User ID або Channel ID одержувача
    /// </summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>
    /// Текст повідомлення
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Ім'я бота (опціонально)
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Іконка бота (опціонально)
    /// </summary>
    public string? IconEmoji { get; set; }

    /// <summary>
    /// Додаткові параметри для форматування
    /// </summary>
    public Dictionary<string, object> AdditionalParameters { get; set; } = new();
}

/// <summary>
/// Інтерфейс для Slack сервісу
/// </summary>
public interface ISlackService
{
    /// <summary>
    /// Відправляє повідомлення через Slack
    /// </summary>
    /// <param name="slackMessage">Slack повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>Ідентифікатор відправленого повідомлення</returns>
    Task<string> SendMessageAsync(SlackMessage slackMessage, CancellationToken cancellationToken = default);
}

/// <summary>
/// Реалізація Slack сервісу (заглушка для демонстрації)
/// </summary>
public sealed class SlackService : ISlackService
{
    private readonly ILogger<SlackService> _logger;

    public SlackService(ILogger<SlackService> logger)
    {
        _logger = logger;
    }

    public async Task<string> SendMessageAsync(SlackMessage slackMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Відправлення Slack повідомлення до каналу/користувача {Channel}", slackMessage.Channel);

            // Симуляція відправлення через Slack Web API
            await Task.Delay(220, cancellationToken);

            // Симуляція випадкової невдачі (10% шанс)
            if (Random.Shared.Next(1, 11) == 1)
            {
                _logger.LogWarning("Помилка при відправленні Slack повідомлення до каналу/користувача {Channel}", slackMessage.Channel);
                throw new InvalidOperationException("Помилка відправлення Slack повідомлення");
            }

            var messageId = $"slack_{Guid.NewGuid():N}";
            _logger.LogInformation("Slack повідомлення успішно відправлено до каналу/користувача {Channel} з ID {MessageId}", 
                slackMessage.Channel, messageId);
            
            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Виняток при відправленні Slack повідомлення до каналу/користувача {Channel}", slackMessage.Channel);
            throw;
        }
    }
}
