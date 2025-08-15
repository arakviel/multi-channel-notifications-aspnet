using MultiChannelNotificationsSample.Domain.Common;

namespace MultiChannelNotificationsSample.Application.Domains.Users.DTOs;

/// <summary>
/// DTO для користувача
/// </summary>
public sealed record UserDto(
    int Id,
    string Name,
    string? Email,
    string? PhoneNumber,
    string? TelegramChatId,
    string? PushToken,
    string? SlackUserId,
    int Age,
    DateTime RegisteredAt,
    bool IsActive,
    NotificationPreferences NotificationPreferences);
