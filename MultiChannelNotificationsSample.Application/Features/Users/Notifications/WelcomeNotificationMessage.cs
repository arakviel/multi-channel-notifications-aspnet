using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Features.Users.Notifications;

/// <summary>
/// Повідомлення про вітання нового користувача
/// </summary>
public class WelcomeNotificationMessage : BaseNotification
{
    private readonly string _userName;
    private readonly DateTime _registeredAt;

    public WelcomeNotificationMessage(string userName, DateTime registeredAt)
    {
        _userName = userName;
        _registeredAt = registeredAt;
    }

    public override string Subject => $"Ласкаво просимо, {_userName}!";

    public override string Content => 
        $"Дякуємо за реєстрацію в нашому сервісі. Ваш акаунт було створено {_registeredAt:dd.MM.yyyy о HH:mm}.";

    public override NotificationPriority Priority => NotificationPriority.High;

    public override List<string> Channels => new() { "email", "database", "push" };

    public override string ToEmail(INotifiable recipient)
    {
        return $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; }}
                    .content {{ padding: 20px; background-color: #f9f9f9; }}
                    .footer {{ padding: 20px; text-align: center; color: #666; }}
                    .highlight {{ color: #4CAF50; font-weight: bold; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>🎉 Ласкаво просимо, {_userName}!</h1>
                    </div>
                    <div class='content'>
                        <p>Вітаємо, <strong>{recipient.Name}</strong>!</p>
                        <p>Дякуємо за реєстрацію в нашому сервісі багатоканальних нотифікацій.</p>
                        <p>Ваш акаунт було створено <span class='highlight'>{_registeredAt:dd.MM.yyyy о HH:mm}</span>.</p>
                        <p>Тепер ви можете користуватися всіма можливостями нашої платформи:</p>
                        <ul>
                            <li>Отримувати нотифікації через різні канали</li>
                            <li>Налаштовувати персональні преференції</li>
                            <li>Керувати своїм профілем</li>
                        </ul>
                    </div>
                    <div class='footer'>
                        <p>З найкращими побажаннями,<br><strong>Команда розробки</strong></p>
                    </div>
                </div>
            </body>
            </html>";
    }

    public override string ToSms(INotifiable recipient)
    {
        return $"Вітаємо, {_userName}! Ваш акаунт створено {_registeredAt:dd.MM.yyyy}. Дякуємо за реєстрацію!";
    }

    public override string ToTelegram(INotifiable recipient)
    {
        return $"🎉 *Ласкаво просимо, {_userName}!*\n\n" +
               $"Вітаємо, {recipient.Name}!\n\n" +
               $"Дякуємо за реєстрацію в нашому сервісі багатоканальних нотифікацій.\n\n" +
               $"📅 Акаунт створено: `{_registeredAt:dd.MM.yyyy о HH:mm}`\n\n" +
               $"Тепер ви можете користуватися всіма можливостями нашої платформи! 🚀";
    }

    public override object ToPush(INotifiable recipient)
    {
        return new
        {
            title = Subject,
            body = $"Дякуємо за реєстрацію! Ваш акаунт готовий до використання.",
            icon = "welcome_icon",
            click_action = "OPEN_APP",
            data = new
            {
                user_id = recipient.Id,
                registered_at = _registeredAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                notification_type = "welcome"
            }
        };
    }

    public override string ToSlack(INotifiable recipient)
    {
        return $":wave: *Ласкаво просимо, {_userName}!*\n\n" +
               $"Вітаємо, {recipient.Name}!\n\n" +
               $"Дякуємо за реєстрацію в нашому сервісі.\n" +
               $":calendar: Акаунт створено: {_registeredAt:dd.MM.yyyy о HH:mm}\n\n" +
               $"Тепер ви можете користуватися всіма можливостями нашої платформи! :rocket:";
    }
}
