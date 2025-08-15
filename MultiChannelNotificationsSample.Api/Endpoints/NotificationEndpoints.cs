using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MultiChannelNotificationsSample.Application.Features.Notifications.Commands.CreateNotification;
using MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetAllNotifications;
using MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetNotificationById;
using MultiChannelNotificationsSample.Application.Services;

namespace MultiChannelNotificationsSample.Api.Endpoints;

/// <summary>
/// Розширення для мапінгу endpoints повідомлень
/// </summary>
public static class NotificationEndpoints
{
    /// <summary>
    /// Мапить endpoints для роботи з повідомленнями
    /// </summary>
    /// <param name="app">Веб-додаток</param>
    /// <returns>Веб-додаток для подальшого налаштування</returns>
    public static WebApplication MapNotificationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/notifications")
            .WithTags("Notifications")
            .WithDescription("Endpoints для управління повідомленнями");

        // GET /api/notifications - Отримати всі повідомлення
        group.MapGet("/", async (IMediator mediator) =>
        {
            var query = new GetAllNotificationsQuery();
            var result = await mediator.Send(query);

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.BadRequest(result.Error);
        })
        .WithName("GetAllNotifications")
        .WithSummary("Отримати всі повідомлення")
        .WithDescription("Повертає список всіх повідомлень у системі")
        .Produces<IEnumerable<object>>(200)
        .Produces<string>(400);

        // GET /api/notifications/{id} - Отримати повідомлення за ID
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var query = new GetNotificationByIdQuery(id);
            var result = await mediator.Send(query);

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.NotFound(result.Error);
        })
        .WithName("GetNotificationById")
        .WithSummary("Отримати повідомлення за ідентифікатором")
        .WithDescription("Повертає конкретне повідомлення за його унікальним ідентифікатором")
        .Produces<object>(200)
        .Produces<string>(404);

        // POST /api/notifications - Створити нове повідомлення
        group.MapPost("/", async (
            [FromBody] CreateNotificationRequest request,
            IMediator mediator,
            IValidator<CreateNotificationCommand> validator) =>
        {
            var command = new CreateNotificationCommand(
                request.Title,
                request.Content,
                request.RecipientEmail,
                request.RecipientName,
                request.RecipientPhoneNumber);

            // Валідація команди
            var validationResult = await validator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return Results.BadRequest(new { Errors = errors });
            }

            var result = await mediator.Send(command);

            return result.IsSuccess 
                ? Results.Created($"/api/notifications/{result.Value.Id}", result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("CreateNotification")
        .WithSummary("Створити нове повідомлення")
        .WithDescription("Створює нове повідомлення в системі")
        .Produces<object>(201)
        .Produces<object>(400);

        // POST /api/notifications/send-pending - Відправити всі повідомлення, що очікують
        group.MapPost("/send-pending", async (NotificationService notificationService) =>
        {
            try
            {
                var sentCount = await notificationService.SendPendingNotificationsAsync();
                return Results.Ok(new { Message = $"Відправлено {sentCount} повідомлень", SentCount = sentCount });
            }
            catch (Exception ex)
            {
                return Results.Problem($"Помилка при відправленні повідомлень: {ex.Message}");
            }
        })
        .WithName("SendPendingNotifications")
        .WithSummary("Відправити всі повідомлення, що очікують")
        .WithDescription("Відправляє всі повідомлення зі статусом 'Очікує'")
        .Produces<object>(200)
        .Produces<object>(500);

        // GET /api/notifications/statistics - Отримати статистику повідомлень
        group.MapGet("/statistics", async (NotificationService notificationService) =>
        {
            try
            {
                var statistics = await notificationService.GetStatisticsAsync();
                return Results.Ok(statistics);
            }
            catch (Exception ex)
            {
                return Results.Problem($"Помилка при отриманні статистики: {ex.Message}");
            }
        })
        .WithName("GetNotificationStatistics")
        .WithSummary("Отримати статистику повідомлень")
        .WithDescription("Повертає статистику по кількості повідомлень за статусами")
        .Produces<object>(200)
        .Produces<object>(500);

        return app;
    }
}

/// <summary>
/// Запит для створення повідомлення
/// </summary>
/// <param name="Title">Заголовок повідомлення</param>
/// <param name="Content">Зміст повідомлення</param>
/// <param name="RecipientEmail">Email одержувача</param>
/// <param name="RecipientName">Ім'я одержувача</param>
/// <param name="RecipientPhoneNumber">Номер телефону одержувача (опціонально)</param>
public sealed record CreateNotificationRequest(
    string Title,
    string Content,
    string RecipientEmail,
    string RecipientName,
    string? RecipientPhoneNumber = null);
