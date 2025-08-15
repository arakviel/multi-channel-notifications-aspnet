using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Events;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Domain.Entities;

/// <summary>
/// Агрегатний корінь для запиту на відправлення нотифікації
/// </summary>
public sealed class NotificationRequest : AggregateRoot<NotificationId>
{
    /// <summary>
    /// Заголовок повідомлення
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Зміст повідомлення
    /// </summary>
    public string Content { get; private set; }

    /// <summary>
    /// Одержувач повідомлення
    /// </summary>
    public Recipient Recipient { get; private set; }

    /// <summary>
    /// Статус повідомлення
    /// </summary>
    public NotificationStatus Status { get; private set; }

    /// <summary>
    /// Дата створення повідомлення
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Дата відправлення повідомлення
    /// </summary>
    public DateTime? SentAt { get; private set; }

    // Приватний конструктор для Entity Framework
    private NotificationRequest() : base(NotificationId.New())
    {
        Title = string.Empty;
        Content = string.Empty;
        Recipient = null!;
    }

    private NotificationRequest(NotificationId id, string title, string content, Recipient recipient)
        : base(id)
    {
        Title = title;
        Content = content;
        Recipient = recipient;
        Status = NotificationStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Створює новий запит на відправлення нотифікації
    /// </summary>
    /// <param name="title">Заголовок повідомлення</param>
    /// <param name="content">Зміст повідомлення</param>
    /// <param name="recipient">Одержувач повідомлення</param>
    /// <returns>Новий запит на нотифікацію</returns>
    public static NotificationRequest Create(string title, string content, Recipient recipient)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок повідомлення не може бути порожнім", nameof(title));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Зміст повідомлення не може бути порожнім", nameof(content));

        var notification = new NotificationRequest(NotificationId.New(), title, content, recipient);
        
        notification.RaiseDomainEvent(new NotificationCreatedEvent(notification.Id, notification.Title, notification.Recipient));
        
        return notification;
    }

    /// <summary>
    /// Позначає повідомлення як відправлене
    /// </summary>
    public void MarkAsSent()
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException("Можна відправити тільки повідомлення зі статусом 'Очікує'");

        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;

        RaiseDomainEvent(new NotificationSentEvent(Id, Recipient));
    }

    /// <summary>
    /// Позначає повідомлення як невдале
    /// </summary>
    /// <param name="reason">Причина невдачі</param>
    public void MarkAsFailed(string reason)
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException("Можна позначити як невдале тільки повідомлення зі статусом 'Очікує'");

        Status = NotificationStatus.Failed;

        RaiseDomainEvent(new NotificationFailedEvent(Id, Recipient, reason));
    }

    /// <summary>
    /// Оновлює зміст повідомлення
    /// </summary>
    /// <param name="title">Новий заголовок</param>
    /// <param name="content">Новий зміст</param>
    public void UpdateContent(string title, string content)
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException("Можна оновити тільки повідомлення зі статусом 'Очікує'");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок повідомлення не може бути порожнім", nameof(title));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Зміст повідомлення не може бути порожнім", nameof(content));

        Title = title;
        Content = content;

        RaiseDomainEvent(new NotificationUpdatedEvent(Id, Title, Content));
    }
}
