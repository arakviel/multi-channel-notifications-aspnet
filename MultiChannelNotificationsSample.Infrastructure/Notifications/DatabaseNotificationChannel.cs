using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Канал нотифікацій для зберігання в базі даних
/// </summary>
public class DatabaseNotificationChannel : INotificationChannel
{
    public string Name => "database";

    private readonly INotificationStorage _storage;
    private readonly ILogger<DatabaseNotificationChannel> _logger;

    public DatabaseNotificationChannel(INotificationStorage storage, ILogger<DatabaseNotificationChannel> logger)
    {
        _storage = storage;
        _logger = logger;
    }

    public bool CanHandle(INotifiable recipient, INotificationMessage message)
    {
        return true; // Database канал завжди доступний
    }

    public async Task<NotificationResult> SendAsync(INotifiable recipient, INotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            // Для database каналу "відправлення" означає збереження в базі даних
            // Це буде зроблено автоматично в NotificationManager через INotificationStorage
            // Тут ми просто повертаємо успішний результат
            
            var notificationId = Guid.NewGuid().ToString();
            
            _logger.LogInformation("Нотифікація збережена в базі даних для користувача {UserId} з ID {NotificationId}", 
                recipient.Id, notificationId);

            return new NotificationResult
            {
                IsSuccess = true,
                ExternalId = notificationId,
                SentAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["recipientId"] = recipient.Id,
                    ["provider"] = "database",
                    ["notificationId"] = notificationId
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка збереження нотифікації в базі даних для користувача {UserId}", recipient.Id);

            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                SentAt = DateTime.UtcNow
            };
        }
    }
}
