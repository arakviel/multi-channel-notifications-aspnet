namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Базовий клас для всіх об'єктів-значень в домені.
/// Об'єкт-значення визначається своїми властивостями, а не ідентифікатором.
/// </summary>
public abstract class ValueObject : IEquatable<ValueObject>
{
    /// <summary>
    /// Повертає компоненти рівності для об'єкта-значення
    /// </summary>
    /// <returns>Перелік компонентів, які визначають рівність</returns>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public bool Equals(ValueObject? other)
    {
        return other is not null && ValuesAreEqual(other);
    }

    public override bool Equals(object? obj)
    {
        return obj is ValueObject valueObject && Equals(valueObject);
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Where(component => component is not null)
            .Aggregate(1, (current, component) => 
                current * 23 + component!.GetHashCode());
    }

    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !Equals(left, right);
    }

    private bool ValuesAreEqual(ValueObject other)
    {
        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }
}
