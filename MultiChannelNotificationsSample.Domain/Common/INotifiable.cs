namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Інтерфейс для об'єктів, які можуть отримувати нотифікації через різні канали
/// </summary>
public interface INotifiable
{
    /// <summary>
    /// Унікальний ідентифікатор одержувача
    /// </summary>
    int Id { get; }

    /// <summary>
    /// Ім'я одержувача
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Email адреса для email нотифікацій
    /// </summary>
    string? Email { get; }

    /// <summary>
    /// Номер телефону для SMS нотифікацій
    /// </summary>
    string? PhoneNumber { get; }

    /// <summary>
    /// Telegram Chat ID для Telegram нотифікацій
    /// </summary>
    string? TelegramChatId { get; }

    /// <summary>
    /// Push токен для push нотифікацій
    /// </summary>
    string? PushToken { get; }

    /// <summary>
    /// Slack User ID для Slack нотифікацій
    /// </summary>
    string? SlackUserId { get; }

    /// <summary>
    /// Налаштування нотифікацій користувача
    /// </summary>
    NotificationPreferences NotificationPreferences { get; }
}

/// <summary>
/// Налаштування нотифікацій користувача
/// </summary>
public class NotificationPreferences
{
    /// <summary>
    /// Дозволені канали нотифікацій
    /// </summary>
    public List<string> EnabledChannels { get; set; } = new();

    /// <summary>
    /// Заборонені типи нотифікацій
    /// </summary>
    public List<string> DisabledNotificationTypes { get; set; } = new();

    /// <summary>
    /// Часовий пояс користувача
    /// </summary>
    public string TimeZone { get; set; } = "UTC";

    /// <summary>
    /// Мова користувача
    /// </summary>
    public string Language { get; set; } = "uk";

    /// <summary>
    /// Години тиші (коли не відправляти нотифікації)
    /// </summary>
    public QuietHours? QuietHours { get; set; }
}

/// <summary>
/// Години тиші для нотифікацій
/// </summary>
public class QuietHours
{
    /// <summary>
    /// Початок тихих годин (година дня 0-23)
    /// </summary>
    public int StartHour { get; set; }

    /// <summary>
    /// Кінець тихих годин (година дня 0-23)
    /// </summary>
    public int EndHour { get; set; }

    /// <summary>
    /// Дні тижня, коли діють тихі години
    /// </summary>
    public List<DayOfWeek> DaysOfWeek { get; set; } = new();
}
