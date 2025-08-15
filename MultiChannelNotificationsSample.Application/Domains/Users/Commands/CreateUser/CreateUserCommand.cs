using MediatR;
using MultiChannelNotificationsSample.Application.Common;

namespace MultiChannelNotificationsSample.Application.Domains.Users.Commands.CreateUser;

/// <summary>
/// Команда для створення нового користувача
/// </summary>
public sealed record CreateUserCommand(
    string Name,
    string? Email,
    int Age) : ICommand<Result<int>>;
