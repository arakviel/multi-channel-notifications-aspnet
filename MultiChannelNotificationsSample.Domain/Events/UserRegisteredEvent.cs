using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Domain.Events;

/// <summary>
/// Доменна подія, яка виникає при реєстрації нового користувача
/// </summary>
/// <param name="UserId">Ідентифікатор користувача</param>
/// <param name="UserName">Ім'я користувача</param>
/// <param name="UserEmail">Email користувача</param>
/// <param name="RegisteredAt">Дата реєстрації</param>
public sealed record UserRegisteredEvent(
    int UserId,
    string UserName,
    string UserEmail,
    DateTime RegisteredAt) : DomainEvent;
