using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.Domains.Users.DTOs;

namespace MultiChannelNotificationsSample.Application.Domains.Users.Queries.GetUser;

/// <summary>
/// Запит для отримання користувача за ідентифікатором
/// </summary>
public sealed record GetUserQuery(int UserId) : IQuery<Result<UserDto>>;
