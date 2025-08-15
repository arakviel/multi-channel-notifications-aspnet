using MediatR;
using Microsoft.AspNetCore.Mvc;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Features.Comments.Notifications;
using MultiChannelNotificationsSample.Application.Features.Orders.Notifications;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Api.Endpoints;

/// <summary>
/// Endpoints для роботи з нотифікаціями
/// </summary>
public static class NotificationsEndpoints
{
    /// <summary>
    /// Мапить endpoints для нотифікацій
    /// </summary>
    /// <param name="app">Веб-додаток</param>
    public static void MapNotificationsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/notifications")
            .WithTags("Notifications")
            .WithOpenApi();

        // GET /api/notifications/channels - отримати доступні канали
        group.MapGet("/channels", GetAvailableChannels)
            .WithName("GetAvailableChannels")
            .WithSummary("Отримати список доступних каналів нотифікацій")
            .Produces<IEnumerable<string>>();

        // POST /api/notifications/send-test - відправити тестову нотифікацію
        group.MapPost("/send-test", SendTestNotification)
            .WithName("SendTestNotification")
            .WithSummary("Відправити тестову нотифікацію користувачу")
            .Produces<NotificationResultDto>()
            .Produces(404)
            .Produces(400);

        // POST /api/notifications/simulate-order - симулювати створення замовлення
        group.MapPost("/simulate-order", SimulateOrderCreated)
            .WithName("SimulateOrderCreated")
            .WithSummary("Симулювати створення замовлення та відправлення нотифікації")
            .Produces(200)
            .Produces(400);

        // POST /api/notifications/simulate-comment - симулювати додавання коментаря
        group.MapPost("/simulate-comment", SimulateCommentAdded)
            .WithName("SimulateCommentAdded")
            .WithSummary("Симулювати додавання коментаря та відправлення нотифікації")
            .Produces(200)
            .Produces(400);

        // GET /api/notifications/history/{userId} - отримати історію нотифікацій
        group.MapGet("/history/{userId:int}", GetNotificationHistory)
            .WithName("GetNotificationHistory")
            .WithSummary("Отримати історію нотифікацій користувача")
            .Produces<IEnumerable<StoredNotification>>()
            .Produces(400);

        // PUT /api/notifications/{notificationId}/mark-read - позначити як прочитане
        group.MapPut("/{notificationId:int}/mark-read", MarkAsRead)
            .WithName("MarkAsRead")
            .WithSummary("Позначити нотифікацію як прочитану")
            .Produces(200)
            .Produces(400);
    }

    private static IResult GetAvailableChannels(INotificationManager notificationManager)
    {
        var channels = notificationManager.GetAvailableChannels();
        return Results.Ok(channels);
    }

    private static async Task<IResult> SendTestNotification(
        [FromBody] SendTestNotificationRequest request,
        IUserRepository userRepository,
        INotificationQueueService queueService)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(UserId.From(request.UserId));
            if (user == null)
            {
                return Results.NotFound($"Користувача з ID {request.UserId} не знайдено");
            }

            var testMessage = new TestNotificationMessage(request.Subject, request.Content, request.Priority);
            
            // Додаємо до черги для фонової обробки
            await queueService.EnqueueNotificationAsync(testMessage, user);

            return Results.Ok(new { Message = "Нотифікацію додано до черги для обробки" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка при відправленні нотифікації: {ex.Message}");
        }
    }

    private static async Task<IResult> SimulateOrderCreated(
        [FromBody] SimulateOrderRequest request,
        IMediator mediator)
    {
        try
        {
            await mediator.Publish(new OrderCreatedNotification
            {
                OrderId = request.OrderId,
                CustomerId = request.CustomerId,
                TotalAmount = request.TotalAmount,
                CreatedAt = DateTime.UtcNow,
                Items = request.Items
            });

            return Results.Ok(new { Message = "Нотифікацію про замовлення додано до черги" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка: {ex.Message}");
        }
    }

    private static async Task<IResult> SimulateCommentAdded(
        [FromBody] SimulateCommentRequest request,
        IMediator mediator)
    {
        try
        {
            await mediator.Publish(new CommentAddedNotification
            {
                CommentId = request.CommentId,
                PostId = request.PostId,
                PostTitle = request.PostTitle,
                AuthorId = request.AuthorId,
                AuthorName = request.AuthorName,
                CommentText = request.CommentText,
                CreatedAt = DateTime.UtcNow,
                PostOwnerId = request.PostOwnerId
            });

            return Results.Ok(new { Message = "Нотифікацію про коментар додано до черги" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка: {ex.Message}");
        }
    }

    private static async Task<IResult> GetNotificationHistory(
        int userId,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        INotificationStorage notificationStorage)
    {
        try
        {
            page = page <= 0 ? 1 : page;
            pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 100);

            var notifications = await notificationStorage.GetNotificationHistoryAsync(userId, page, pageSize);
            return Results.Ok(notifications);
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка: {ex.Message}");
        }
    }

    private static async Task<IResult> MarkAsRead(
        int notificationId,
        INotificationStorage notificationStorage)
    {
        try
        {
            await notificationStorage.MarkAsReadAsync(notificationId);
            return Results.Ok(new { Message = "Нотифікацію позначено як прочитану" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Помилка: {ex.Message}");
        }
    }
}

/// <summary>
/// Тестове повідомлення нотифікації
/// </summary>
public sealed class TestNotificationMessage : BaseNotification
{
    private readonly string _subject;
    private readonly string _content;
    private readonly NotificationPriority _priority;

    public TestNotificationMessage(string subject, string content, NotificationPriority priority)
    {
        _subject = subject;
        _content = content;
        _priority = priority;
    }

    public override string Subject => _subject;
    public override string Content => _content;
    public override NotificationPriority Priority => _priority;
    public override List<string> Channels => new() { "email", "sms", "telegram", "push", "database", "slack" };
}

/// <summary>
/// Запит на відправлення тестової нотифікації
/// </summary>
public sealed record SendTestNotificationRequest(
    int UserId,
    string Subject,
    string Content,
    NotificationPriority Priority = NotificationPriority.Normal);

/// <summary>
/// DTO результату нотифікації
/// </summary>
public sealed record NotificationResultDto(
    int UserId,
    Dictionary<string, ChannelResultDto> Results);

/// <summary>
/// DTO результату каналу
/// </summary>
public sealed record ChannelResultDto(
    bool IsSuccess,
    string? ExternalId,
    string? ErrorMessage,
    DateTime SentAt,
    Dictionary<string, object> Metadata);

/// <summary>
/// Запит на симуляцію замовлення
/// </summary>
public sealed record SimulateOrderRequest(
    int OrderId,
    int CustomerId,
    decimal TotalAmount,
    List<OrderItem> Items);

/// <summary>
/// Запит на симуляцію коментаря
/// </summary>
public sealed record SimulateCommentRequest(
    int CommentId,
    int PostId,
    string PostTitle,
    int AuthorId,
    string AuthorName,
    string CommentText,
    int PostOwnerId);
