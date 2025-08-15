using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Application.DTOs;

/// <summary>
/// DTO для повідомлення
/// </summary>
public sealed record NotificationDto
{
    /// <summary>
    /// Ідентифікатор повідомлення
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Заголовок повідомлення
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Зміст повідомлення
    /// </summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>
    /// Одержувач повідомлення
    /// </summary>
    public RecipientDto Recipient { get; init; } = null!;

    /// <summary>
    /// Статус повідомлення
    /// </summary>
    public NotificationStatus Status { get; init; }

    /// <summary>
    /// Дата створення повідомлення
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Дата відправлення повідомлення
    /// </summary>
    public DateTime? SentAt { get; init; }
}
