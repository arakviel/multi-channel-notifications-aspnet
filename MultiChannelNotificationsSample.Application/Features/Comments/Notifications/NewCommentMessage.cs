using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Features.Comments.Notifications;

/// <summary>
/// Повідомлення про новий коментар
/// </summary>
public class NewCommentMessage : BaseNotification
{
    private readonly string _authorName;
    private readonly string _commentText;
    private readonly int _postId;
    private readonly string _postTitle;
    private readonly DateTime _createdAt;

    public NewCommentMessage(string authorName, string commentText, int postId, string postTitle, DateTime createdAt)
    {
        _authorName = authorName;
        _commentText = commentText;
        _postId = postId;
        _postTitle = postTitle;
        _createdAt = createdAt;
    }

    public override string Subject => $"Новий коментар від {_authorName}";

    public override string Content => $"До вашого поста \"{_postTitle}\" додано новий коментар: {_commentText}";

    public override NotificationPriority Priority => NotificationPriority.Normal;

    public override List<string> Channels => new() { "email", "database", "push", "telegram" };

    public override string ToEmail(INotifiable recipient)
    {
        var shortComment = _commentText.Length > 200 ? _commentText.Substring(0, 197) + "..." : _commentText;

        return $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #FF9800; color: white; padding: 20px; text-align: center; }}
                    .content {{ padding: 20px; background-color: #f9f9f9; }}
                    .comment-box {{ background-color: white; border-left: 4px solid #FF9800; padding: 15px; margin: 15px 0; }}
                    .post-title {{ color: #FF9800; font-weight: bold; }}
                    .author {{ color: #666; font-style: italic; }}
                    .footer {{ padding: 20px; text-align: center; color: #666; }}
                    .btn {{ display: inline-block; padding: 10px 20px; background-color: #FF9800; color: white; text-decoration: none; border-radius: 5px; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>💬 Новий коментар</h1>
                    </div>
                    <div class='content'>
                        <p>Вітаємо, <strong>{recipient.Name}</strong>!</p>
                        <p>До вашого поста додано новий коментар.</p>
                        
                        <p><strong>Пост:</strong> <span class='post-title'>{_postTitle}</span></p>
                        <p><strong>Автор коментаря:</strong> {_authorName}</p>
                        <p><strong>Дата:</strong> {_createdAt:dd.MM.yyyy о HH:mm}</p>

                        <div class='comment-box'>
                            <p><strong>Коментар:</strong></p>
                            <p>{shortComment}</p>
                        </div>

                        <p style='text-align: center;'>
                            <a href='https://example.com/posts/{_postId}#comments' class='btn'>Переглянути пост</a>
                        </p>
                    </div>
                    <div class='footer'>
                        <p>З повагою,<br><strong>Команда блогу</strong></p>
                    </div>
                </div>
            </body>
            </html>";
    }

    public override string ToSms(INotifiable recipient)
    {
        var shortComment = _commentText.Length > 80 ? _commentText.Substring(0, 77) + "..." : _commentText;
        return $"Новий коментар від {_authorName}: {shortComment}";
    }

    public override string ToTelegram(INotifiable recipient)
    {
        var shortComment = _commentText.Length > 300 ? _commentText.Substring(0, 297) + "..." : _commentText;

        return $"💬 *Новий коментар*\n\n" +
               $"Вітаємо, {recipient.Name}!\n\n" +
               $"📝 *Пост:* {_postTitle}\n" +
               $"👤 *Автор:* {_authorName}\n" +
               $"📅 *Дата:* `{_createdAt:dd.MM.yyyy о HH:mm}`\n\n" +
               $"💭 *Коментар:*\n_{shortComment}_\n\n" +
               $"[Переглянути пост](https://example.com/posts/{_postId}#comments)";
    }

    public override object ToPush(INotifiable recipient)
    {
        var shortComment = _commentText.Length > 100 ? _commentText.Substring(0, 97) + "..." : _commentText;

        return new
        {
            title = Subject,
            body = shortComment,
            icon = "comment_icon",
            click_action = $"OPEN_POST_{_postId}",
            data = new
            {
                post_id = _postId,
                comment_id = _postId, // Припускаємо, що це буде передано
                author_name = _authorName,
                notification_type = "new_comment"
            }
        };
    }

    public override string ToSlack(INotifiable recipient)
    {
        var shortComment = _commentText.Length > 200 ? _commentText.Substring(0, 197) + "..." : _commentText;

        return $":speech_balloon: *Новий коментар*\n\n" +
               $"Вітаємо, {recipient.Name}!\n\n" +
               $":memo: *Пост:* {_postTitle}\n" +
               $":bust_in_silhouette: *Автор:* {_authorName}\n" +
               $":calendar: *Дата:* {_createdAt:dd.MM.yyyy о HH:mm}\n\n" +
               $":thought_balloon: *Коментар:*\n> {shortComment}\n\n" +
               $"<https://example.com/posts/{_postId}#comments|Переглянути пост>";
    }
}
