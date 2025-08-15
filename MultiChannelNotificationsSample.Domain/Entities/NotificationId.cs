using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.Entities;

/// <summary>
/// Об'єкт-значення для ідентифікатора повідомлення
/// </summary>
public sealed class NotificationId : ValueObject
{
    public Guid Value { get; }

    private NotificationId(Guid value)
    {
        Value = value;
    }

    /// <summary>
    /// Створює новий ідентифікатор повідомлення
    /// </summary>
    /// <returns>Новий ідентифікатор</returns>
    public static NotificationId New() => new(Guid.NewGuid());

    /// <summary>
    /// Створює ідентифікатор з існуючого значення
    /// </summary>
    /// <param name="value">Значення ідентифікатора</param>
    /// <returns>Ідентифікатор повідомлення</returns>
    public static NotificationId From(Guid value) => new(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(NotificationId id) => id.Value;
    public static implicit operator NotificationId(Guid value) => From(value);
}
