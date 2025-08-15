using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Notifications;

/// <summary>
/// Реалізація менеджера нотифікацій
/// </summary>
public class NotificationManager : INotificationManager
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationManager> _logger;
    private readonly INotificationStorage _storage;
    private readonly IEnumerable<INotificationChannel> _channels;

    public NotificationManager(
        IServiceProvider serviceProvider,
        ILogger<NotificationManager> logger,
        INotificationStorage storage,
        IEnumerable<INotificationChannel> channels)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _storage = storage;
        _channels = channels;
    }

    public async Task<Dictionary<string, NotificationResult>> SendAsync(INotificationMessage message, INotifiable recipient, CancellationToken cancellationToken = default)
    {
        var results = new Dictionary<string, NotificationResult>();
        var availableChannels = message.GetChannelsFor(recipient);

        _logger.LogInformation("Відправлення нотифікації '{Subject}' користувачу {UserId} через канали: {Channels}",
            message.Subject, recipient.Id, string.Join(", ", availableChannels));

        foreach (var channelName in availableChannels)
        {
            try
            {
                var result = await SendViaChannelAsync(message, recipient, channelName, cancellationToken);
                results[channelName] = result;

                // Зберігаємо результат
                await _storage.StoreNotificationResultAsync(recipient, message, channelName, result, cancellationToken);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Нотифікація успішно відправлена через канал {Channel} користувачу {UserId}",
                        channelName, recipient.Id);
                }
                else
                {
                    _logger.LogWarning("Помилка відправлення нотифікації через канал {Channel} користувачу {UserId}: {Error}",
                        channelName, recipient.Id, result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Виняток при відправленні нотифікації через канал {Channel} користувачу {UserId}",
                    channelName, recipient.Id);

                var errorResult = new NotificationResult
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message,
                    SentAt = DateTime.UtcNow
                };

                results[channelName] = errorResult;
                await _storage.StoreNotificationResultAsync(recipient, message, channelName, errorResult, cancellationToken);
            }
        }

        return results;
    }

    public async Task<Dictionary<INotifiable, Dictionary<string, NotificationResult>>> SendAsync(INotificationMessage message, IEnumerable<INotifiable> recipients, CancellationToken cancellationToken = default)
    {
        var allResults = new Dictionary<INotifiable, Dictionary<string, NotificationResult>>();

        var tasks = recipients.Select(async recipient =>
        {
            var results = await SendAsync(message, recipient, cancellationToken);
            return new { Recipient = recipient, Results = results };
        });

        var completedTasks = await Task.WhenAll(tasks);

        foreach (var task in completedTasks)
        {
            allResults[task.Recipient] = task.Results;
        }

        return allResults;
    }

    public async Task<NotificationResult> SendViaChannelAsync(INotificationMessage message, INotifiable recipient, string channelName, CancellationToken cancellationToken = default)
    {
        var channel = _channels.FirstOrDefault(c => c.Name == channelName);
        if (channel == null)
        {
            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = $"Невідомий канал: {channelName}",
                SentAt = DateTime.UtcNow
            };
        }

        if (!channel.CanHandle(recipient, message))
        {
            return new NotificationResult
            {
                IsSuccess = false,
                ErrorMessage = $"Канал {channelName} не може обробити повідомлення для користувача {recipient.Id}",
                SentAt = DateTime.UtcNow
            };
        }

        return await channel.SendAsync(recipient, message, cancellationToken);
    }

    public List<string> GetAvailableChannels()
    {
        return _channels.Select(c => c.Name).ToList();
    }

    public bool IsChannelAvailable(string channelName)
    {
        return _channels.Any(c => c.Name == channelName);
    }
}


