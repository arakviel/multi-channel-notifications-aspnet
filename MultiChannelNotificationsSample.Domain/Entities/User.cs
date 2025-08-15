using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Events;

namespace MultiChannelNotificationsSample.Domain.Entities;

/// <summary>
/// Агрегатний корінь для користувача
/// </summary>
public sealed class User : AggregateRoot<UserId>, INotifiable
{
    /// <summary>
    /// Ім'я користувача
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Email адреса користувача
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Номер телефону користувача
    /// </summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>
    /// Telegram Chat ID користувача
    /// </summary>
    public string? TelegramChatId { get; private set; }

    /// <summary>
    /// Push токен користувача
    /// </summary>
    public string? PushToken { get; private set; }

    /// <summary>
    /// Slack User ID користувача
    /// </summary>
    public string? SlackUserId { get; private set; }

    /// <summary>
    /// Вік користувача
    /// </summary>
    public int Age { get; private set; }

    /// <summary>
    /// Дата реєстрації користувача
    /// </summary>
    public DateTime RegisteredAt { get; private set; }

    /// <summary>
    /// Чи активний користувач
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Налаштування нотифікацій користувача
    /// </summary>
    public NotificationPreferences NotificationPreferences { get; private set; }

    // Приватний конструктор для Entity Framework
    private User() : base(UserId.From(1))
    {
        Name = string.Empty;
        NotificationPreferences = new NotificationPreferences();
    }

    private User(UserId id, string name, string? email, int age) : base(id)
    {
        Name = name;
        Email = email;
        Age = age;
        RegisteredAt = DateTime.UtcNow;
        IsActive = true;
        NotificationPreferences = new NotificationPreferences
        {
            EnabledChannels = new List<string> { "email", "database" },
            Language = "uk",
            TimeZone = "Europe/Kiev"
        };
    }

    /// <summary>
    /// Створює нового користувача
    /// </summary>
    /// <param name="id">Ідентифікатор користувача</param>
    /// <param name="name">Ім'я користувача</param>
    /// <param name="email">Email адреса</param>
    /// <param name="age">Вік користувача</param>
    /// <returns>Новий користувач</returns>
    public static User Create(UserId id, string name, string? email, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я користувача не може бути порожнім", nameof(name));

        if (age < 0 || age > 150)
            throw new ArgumentException("Вік користувача повинен бути від 0 до 150 років", nameof(age));

        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
            throw new ArgumentException("Некоректний формат email", nameof(email));

        var user = new User(id, name, email, age);
        
        user.RaiseDomainEvent(new UserRegisteredEvent(user.Id.Value, user.Name, user.Email ?? string.Empty, user.RegisteredAt));
        
        return user;
    }

    /// <summary>
    /// Оновлює контактну інформацію користувача
    /// </summary>
    /// <param name="email">Новий email</param>
    /// <param name="phoneNumber">Новий номер телефону</param>
    public void UpdateContactInfo(string? email, string? phoneNumber)
    {
        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
            throw new ArgumentException("Некоректний формат email", nameof(email));

        if (!string.IsNullOrWhiteSpace(phoneNumber) && !IsValidPhoneNumber(phoneNumber))
            throw new ArgumentException("Некоректний формат номера телефону", nameof(phoneNumber));

        Email = email;
        PhoneNumber = phoneNumber;

        RaiseDomainEvent(new UserContactInfoUpdatedEvent(Id.Value, Email, PhoneNumber));
    }

    /// <summary>
    /// Встановлює Telegram Chat ID
    /// </summary>
    /// <param name="telegramChatId">Telegram Chat ID</param>
    public void SetTelegramChatId(string telegramChatId)
    {
        if (string.IsNullOrWhiteSpace(telegramChatId))
            throw new ArgumentException("Telegram Chat ID не може бути порожнім", nameof(telegramChatId));

        TelegramChatId = telegramChatId;
        
        // Додаємо Telegram до дозволених каналів
        if (!NotificationPreferences.EnabledChannels.Contains("telegram"))
        {
            NotificationPreferences.EnabledChannels.Add("telegram");
        }
    }

    /// <summary>
    /// Встановлює Push токен
    /// </summary>
    /// <param name="pushToken">Push токен</param>
    public void SetPushToken(string pushToken)
    {
        if (string.IsNullOrWhiteSpace(pushToken))
            throw new ArgumentException("Push токен не може бути порожнім", nameof(pushToken));

        PushToken = pushToken;
        
        // Додаємо Push до дозволених каналів
        if (!NotificationPreferences.EnabledChannels.Contains("push"))
        {
            NotificationPreferences.EnabledChannels.Add("push");
        }
    }

    /// <summary>
    /// Встановлює Slack User ID
    /// </summary>
    /// <param name="slackUserId">Slack User ID</param>
    public void SetSlackUserId(string slackUserId)
    {
        if (string.IsNullOrWhiteSpace(slackUserId))
            throw new ArgumentException("Slack User ID не може бути порожнім", nameof(slackUserId));

        SlackUserId = slackUserId;
        
        // Додаємо Slack до дозволених каналів
        if (!NotificationPreferences.EnabledChannels.Contains("slack"))
        {
            NotificationPreferences.EnabledChannels.Add("slack");
        }
    }

    /// <summary>
    /// Оновлює налаштування нотифікацій
    /// </summary>
    /// <param name="preferences">Нові налаштування</param>
    public void UpdateNotificationPreferences(NotificationPreferences preferences)
    {
        NotificationPreferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        
        RaiseDomainEvent(new UserNotificationPreferencesUpdatedEvent(Id.Value, preferences));
    }

    /// <summary>
    /// Деактивує користувача
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        RaiseDomainEvent(new UserDeactivatedEvent(Id.Value, Name));
    }

    /// <summary>
    /// Активує користувача
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        RaiseDomainEvent(new UserActivatedEvent(Id.Value, Name));
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsValidPhoneNumber(string phoneNumber)
    {
        return phoneNumber.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' ' || c == '(' || c == ')');
    }

    // Реалізація INotifiable
    int INotifiable.Id => Id.Value;
}
