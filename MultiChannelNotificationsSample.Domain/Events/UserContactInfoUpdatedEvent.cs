using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при оновленні контактної інформації користувача
/// </summary>
/// <param name="UserId">Ідентифікатор користувача</param>
/// <param name="Email">Новий email</param>
/// <param name="PhoneNumber">Новий номер телефону</param>
public sealed record UserContactInfoUpdatedEvent(
    int UserId,
    string? Email,
    string? PhoneNumber) : DomainEvent;
