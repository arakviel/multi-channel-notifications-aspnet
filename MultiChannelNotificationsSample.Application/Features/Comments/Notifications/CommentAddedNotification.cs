using MediatR;

namespace MultiChannelNotificationsSample.Application.Features.Comments.Notifications;

/// <summary>
/// Нотифікація про додавання нового коментаря
/// </summary>
public class CommentAddedNotification : INotification
{
    /// <summary>
    /// Ідентифікатор коментаря
    /// </summary>
    public int CommentId { get; set; }

    /// <summary>
    /// Ідентифікатор поста
    /// </summary>
    public int PostId { get; set; }

    /// <summary>
    /// Заголовок поста
    /// </summary>
    public string PostTitle { get; set; } = string.Empty;

    /// <summary>
    /// Ідентифікатор автора коментаря
    /// </summary>
    public int AuthorId { get; set; }

    /// <summary>
    /// Ім'я автора коментаря
    /// </summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Текст коментаря
    /// </summary>
    public string CommentText { get; set; } = string.Empty;

    /// <summary>
    /// Дата створення коментаря
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Ідентифікатор власника поста (одержувача нотифікації)
    /// </summary>
    public int PostOwnerId { get; set; }
}
