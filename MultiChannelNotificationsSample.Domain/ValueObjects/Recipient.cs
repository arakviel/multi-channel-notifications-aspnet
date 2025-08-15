using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.ValueObjects;

/// <summary>
/// Об'єкт-значення для одержувача повідомлення
/// </summary>
public sealed class Recipient : ValueObject
{
    /// <summary>
    /// Email адреса одержувача
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Ім'я одержувача
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Номер телефону одержувача (опціонально)
    /// </summary>
    public string? PhoneNumber { get; }

    private Recipient(string email, string name, string? phoneNumber = null)
    {
        Email = email;
        Name = name;
        PhoneNumber = phoneNumber;
    }

    /// <summary>
    /// Створює нового одержувача
    /// </summary>
    /// <param name="email">Email адреса</param>
    /// <param name="name">Ім'я одержувача</param>
    /// <param name="phoneNumber">Номер телефону (опціонально)</param>
    /// <returns>Новий об'єкт одержувача</returns>
    public static Recipient Create(string email, string name, string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email не може бути порожнім", nameof(email));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я не може бути порожнім", nameof(name));

        if (!IsValidEmail(email))
            throw new ArgumentException("Некоректний формат email", nameof(email));

        if (!string.IsNullOrWhiteSpace(phoneNumber) && !IsValidPhoneNumber(phoneNumber))
            throw new ArgumentException("Некоректний формат номера телефону", nameof(phoneNumber));

        return new Recipient(email, name, phoneNumber);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Email;
        yield return Name;
        yield return PhoneNumber;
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
        // Проста валідація номера телефону
        return phoneNumber.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' ' || c == '(' || c == ')');
    }

    public override string ToString() => $"{Name} <{Email}>";
}
