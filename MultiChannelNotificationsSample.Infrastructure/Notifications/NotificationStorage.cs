using Microsoft.EntityFrameworkCore;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Infrastructure.Persistence;

namespace MultiChannelNotificationsSample.Infrastructure.Notifications;

/// <summary>
/// Реалізація сховища нотифікацій
/// </summary>
public class NotificationStorage : INotificationStorage
{
    private readonly ApplicationDbContext _context;

    public NotificationStorage(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task StoreNotificationResultAsync(INotifiable recipient, INotificationMessage message, string channel, NotificationResult result, CancellationToken cancellationToken = default)
    {
        var notificationLog = new NotificationLog
        {
            RecipientId = recipient.Id,
            Subject = message.Subject,
            Content = message.Content,
            Channel = channel,
            Priority = message.Priority,
            IsSuccess = result.IsSuccess,
            ErrorMessage = result.ErrorMessage,
            ExternalId = result.ExternalId,
            CreatedAt = DateTime.UtcNow,
            SentAt = result.SentAt,
            IsRead = false,
            Data = message.Data,
            Metadata = result.Metadata
        };

        _context.NotificationLogs.Add(notificationLog);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<StoredNotification>> GetNotificationHistoryAsync(int recipientId, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var notifications = await _context.NotificationLogs
            .Where(n => n.RecipientId == recipientId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new StoredNotification
            {
                Id = n.Id,
                RecipientId = n.RecipientId,
                Subject = n.Subject,
                Content = n.Content,
                Channel = n.Channel,
                Priority = n.Priority,
                IsSuccess = n.IsSuccess,
                ErrorMessage = n.ErrorMessage,
                CreatedAt = n.CreatedAt,
                SentAt = n.SentAt,
                IsRead = n.IsRead,
                ReadAt = n.ReadAt,
                Data = n.Data
            })
            .ToListAsync(cancellationToken);

        return notifications;
    }

    public async Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await _context.NotificationLogs
            .FirstOrDefaultAsync(n => n.Id == notificationId, cancellationToken);

        if (notification != null && !notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

/// <summary>
/// Сутність для логування результатів відправлення нотифікацій
/// </summary>
public class NotificationLog
{
    /// <summary>
    /// Ідентифікатор нотифікації
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ідентифікатор одержувача
    /// </summary>
    public int RecipientId { get; set; }

    /// <summary>
    /// Тема повідомлення
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Зміст повідомлення
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Канал відправлення
    /// </summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>
    /// Пріоритет нотифікації
    /// </summary>
    public NotificationPriority Priority { get; set; }

    /// <summary>
    /// Чи була нотифікація успішно відправлена
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Повідомлення про помилку
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Зовнішній ідентифікатор (від провайдера)
    /// </summary>
    public string? ExternalId { get; set; }

    /// <summary>
    /// Час створення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Час відправлення
    /// </summary>
    public DateTime? SentAt { get; set; }

    /// <summary>
    /// Чи прочитана нотифікація
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Час прочитання
    /// </summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// Додаткові дані (JSON)
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();

    /// <summary>
    /// Метадані результату (JSON)
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}
