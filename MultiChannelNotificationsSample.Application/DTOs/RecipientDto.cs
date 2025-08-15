namespace MultiChannelNotificationsSample.Application.DTOs;

/// <summary>
/// DTO для одержувача повідомлення
/// </summary>
public sealed record RecipientDto
{
    /// <summary>
    /// Email адреса одержувача
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Ім'я одержувача
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Номер телефону одержувача (опціонально)
    /// </summary>
    public string? PhoneNumber { get; init; }
}
