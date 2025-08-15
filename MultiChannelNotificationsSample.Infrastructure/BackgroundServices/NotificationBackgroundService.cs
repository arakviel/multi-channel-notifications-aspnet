using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;

namespace MultiChannelNotificationsSample.Infrastructure.BackgroundServices;

/// <summary>
/// Фоновий сервіс для обробки черги нотифікацій
/// </summary>
public sealed class NotificationBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationBackgroundService> _logger;
    private readonly TimeSpan _processingInterval = TimeSpan.FromSeconds(5);
    private readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);
    private readonly int _maxRetryCount = 3;

    public NotificationBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<NotificationBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Фоновий сервіс обробки нотифікацій запущено");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessNotificationQueue(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка в фоновому сервісі обробки нотифікацій");
            }

            await Task.Delay(_processingInterval, stoppingToken);
        }

        _logger.LogInformation("Фоновий сервіс обробки нотифікацій зупинено");
    }

    private async Task ProcessNotificationQueue(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var queueService = scope.ServiceProvider.GetRequiredService<NotificationQueueService>();
        var processor = scope.ServiceProvider.GetRequiredService<INotificationProcessor>();

        var processedCount = 0;
        var maxBatchSize = 10; // Обробляємо максимум 10 нотифікацій за раз

        while (processedCount < maxBatchSize && !cancellationToken.IsCancellationRequested)
        {
            var queueItem = queueService.DequeueNotification();
            if (queueItem == null)
            {
                break; // Черга порожня
            }

            // Перевіряємо, чи не заплановано елемент на пізніше
            if (queueItem.ScheduledAt.HasValue && queueItem.ScheduledAt.Value > DateTime.UtcNow)
            {
                // Повертаємо елемент до черги
                queueService.RequeueNotification(queueItem, TimeSpan.Zero);
                continue;
            }

            try
            {
                var success = await processor.ProcessNotificationAsync(queueItem, cancellationToken);

                if (!success && queueItem.RetryCount < _maxRetryCount)
                {
                    // Повертаємо до черги для повторної спроби
                    queueService.RequeueNotification(queueItem, _retryDelay);
                }
                else if (!success)
                {
                    // Максимальна кількість спроб вичерпана
                    _logger.LogError("Не вдалося обробити нотифікацію '{Subject}' для користувача {UserId} " +
                        "після {MaxRetryCount} спроб. Нотифікацію відхилено.",
                        queueItem.Message.Subject, queueItem.Recipient.Id, _maxRetryCount);
                }

                processedCount++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Виняток при обробці нотифікації '{Subject}' для користувача {UserId}",
                    queueItem.Message.Subject, queueItem.Recipient.Id);

                // У випадку винятку також намагаємося повторити
                if (queueItem.RetryCount < _maxRetryCount)
                {
                    queueService.RequeueNotification(queueItem, _retryDelay);
                }
            }
        }

        if (processedCount > 0)
        {
            _logger.LogDebug("Оброблено {ProcessedCount} нотифікацій. Залишилося в черзі: {QueueCount}",
                processedCount, queueService.QueueCount);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Зупинка фонового сервісу обробки нотифікацій...");
        await base.StopAsync(cancellationToken);
    }
}
