using MediatR;
using Microsoft.AspNetCore.Mvc;
using MultiChannelNotificationsSample.Application.Domains.Users.Commands.CreateUser;
using MultiChannelNotificationsSample.Application.Domains.Users.DTOs;
using MultiChannelNotificationsSample.Application.Domains.Users.Queries.GetUser;
using MultiChannelNotificationsSample.Application.Features.Users.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Api.Endpoints;

/// <summary>
/// Endpoints для роботи з користувачами
/// </summary>
public static class UsersEndpoints
{
    /// <summary>
    /// Мапить endpoints для користувачів
    /// </summary>
    /// <param name="app">Веб-додаток</param>
    public static void MapUsersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .WithOpenApi();

        // GET /api/users - отримати всіх активних користувачів
        group.MapGet("/", GetAllUsers)
            .WithName("GetAllUsers")
            .WithSummary("Отримати список всіх активних користувачів")
            .Produces<IEnumerable<UserDto>>();

        // GET /api/users/{id} - отримати користувача за ID
        group.MapGet("/{id:int}", GetUserById)
            .WithName("GetUserById")
            .WithSummary("Отримати користувача за ідентифікатором")
            .Produces<UserDto>()
            .Produces(404);

        // POST /api/users - створити нового користувача
        group.MapPost("/", CreateUser)
            .WithName("CreateUser")
            .WithSummary("Створити нового користувача")
            .Produces<UserDto>(201)
            .Produces(400);

        // PUT /api/users/{id}/contact-info - оновити контактну інформацію
        group.MapPut("/{id:int}/contact-info", UpdateContactInfo)
            .WithName("UpdateContactInfo")
            .WithSummary("Оновити контактну інформацію користувача")
            .Produces<UserDto>()
            .Produces(404)
            .Produces(400);
    }

    private static async Task<IResult> GetAllUsers(
        IUserRepository userRepository)
    {
        var users = await userRepository.GetActiveUsersAsync();
        var userDtos = users.Select(MapToDto);
        return Results.Ok(userDtos);
    }

    private static async Task<IResult> GetUserById(
        int id,
        IUserRepository userRepository)
    {
        var user = await userRepository.GetByIdAsync(UserId.From(id));
        if (user == null)
        {
            return Results.NotFound($"Користувача з ID {id} не знайдено");
        }

        return Results.Ok(MapToDto(user));
    }

    private static async Task<IResult> CreateUser(
        [FromBody] CreateUserRequest request,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMediator mediator)
    {
        try
        {
            // Перевіряємо, чи не існує користувач з таким email
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var existingUser = await userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return Results.BadRequest($"Користувач з email {request.Email} вже існує");
                }
            }

            // Отримуємо наступний доступний ID
            var nextId = await userRepository.GetNextIdAsync();

            // Створюємо користувача
            var user = User.Create(nextId, request.Name, request.Email, request.Age);

            // Зберігаємо в репозиторії
            await userRepository.AddAsync(user);
            await unitOfWork.SaveChangesAsync();

            // Відправляємо нотифікацію про реєстрацію
            await mediator.Publish(new UserRegisteredNotification
            {
                UserId = user.Id.Value,
                UserName = user.Name,
                UserEmail = user.Email ?? string.Empty,
                RegisteredAt = user.RegisteredAt
            });

            var userDto = MapToDto(user);
            return Results.Created($"/api/users/{user.Id.Value}", userDto);
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка при створенні користувача: {ex.Message}");
        }
    }

    private static async Task<IResult> UpdateContactInfo(
        int id,
        [FromBody] UpdateContactInfoRequest request,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(UserId.From(id));
            if (user == null)
            {
                return Results.NotFound($"Користувача з ID {id} не знайдено");
            }

            user.UpdateContactInfo(request.Email, request.PhoneNumber);

            if (!string.IsNullOrWhiteSpace(request.TelegramChatId))
                user.SetTelegramChatId(request.TelegramChatId);

            if (!string.IsNullOrWhiteSpace(request.PushToken))
                user.SetPushToken(request.PushToken);

            if (!string.IsNullOrWhiteSpace(request.SlackUserId))
                user.SetSlackUserId(request.SlackUserId);

            await userRepository.UpdateAsync(user);
            await unitOfWork.SaveChangesAsync();

            return Results.Ok(MapToDto(user));
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка при оновленні: {ex.Message}");
        }
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto(
            user.Id.Value,
            user.Name,
            user.Email,
            user.PhoneNumber,
            user.TelegramChatId,
            user.PushToken,
            user.SlackUserId,
            user.Age,
            user.RegisteredAt,
            user.IsActive,
            user.NotificationPreferences);
    }
}

/// <summary>
/// Запит на створення користувача
/// </summary>
public sealed record CreateUserRequest(
    string Name,
    string? Email,
    int Age);

/// <summary>
/// Запит на оновлення контактної інформації
/// </summary>
public sealed record UpdateContactInfoRequest(
    string? Email,
    string? PhoneNumber,
    string? TelegramChatId,
    string? PushToken,
    string? SlackUserId);
