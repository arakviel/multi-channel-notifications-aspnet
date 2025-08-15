using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.Entities;

/// <summary>
/// Об'єкт-значення для ідентифікатора користувача
/// </summary>
public sealed class UserId : ValueObject
{
    public int Value { get; }

    private UserId(int value)
    {
        if (value <= 0)
            throw new ArgumentException("Ідентифікатор користувача повинен бути більше нуля", nameof(value));
        
        Value = value;
    }

    /// <summary>
    /// Створює ідентифікатор з існуючого значення
    /// </summary>
    /// <param name="value">Значення ідентифікатора</param>
    /// <returns>Ідентифікатор користувача</returns>
    public static UserId From(int value) => new(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator int(UserId id) => id.Value;
    public static implicit operator UserId(int value) => From(value);
}
