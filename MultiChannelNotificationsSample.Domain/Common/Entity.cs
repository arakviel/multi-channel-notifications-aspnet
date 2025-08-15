namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Базовий клас для всіх сутностей в домені.
/// Сутність має унікальний ідентифікатор та може відстежувати доменні події.
/// </summary>
/// <typeparam name="TId">Тип ідентифікатора сутності</typeparam>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Унікальний ідентифікатор сутності
    /// </summary>
    public TId Id { get; protected set; }

    /// <summary>
    /// Доменні події, які були згенеровані цією сутністю
    /// </summary>
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected Entity(TId id)
    {
        Id = id;
    }

    /// <summary>
    /// Додає доменну подію до списку подій сутності
    /// </summary>
    /// <param name="domainEvent">Доменна подія для додавання</param>
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Очищає всі доменні події
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public bool Equals(Entity<TId>? other)
    {
        return other is not null && Id.Equals(other.Id);
    }

    public override bool Equals(object? obj)
    {
        return obj is Entity<TId> entity && Equals(entity);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
    {
        return !Equals(left, right);
    }
}
