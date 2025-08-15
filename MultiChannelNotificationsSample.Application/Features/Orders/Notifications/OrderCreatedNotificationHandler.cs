using Microsoft.Extensions.Logging;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Application.Features.Orders.Notifications;

/// <summary>
/// Обробник нотифікації про створення замовлення
/// </summary>
public class OrderCreatedNotificationHandler : NotificationHandler<OrderCreatedNotification>
{
    private readonly IUserRepository _userRepository;

    public OrderCreatedNotificationHandler(
        INotificationQueueService queueService,
        IUserRepository userRepository,
        ILogger<OrderCreatedNotificationHandler> logger)
        : base(queueService, logger)
    {
        _userRepository = userRepository;
    }

    protected override async Task<IEnumerable<INotifiable>> GetRecipientsAsync(OrderCreatedNotification notification)
    {
        var customer = await _userRepository.GetByIdAsync(notification.CustomerId);
        return customer != null ? new[] { customer } : Array.Empty<INotifiable>();
    }

    protected override async Task<INotificationMessage> CreateNotificationMessageAsync(OrderCreatedNotification notification)
    {
        await Task.CompletedTask;
        return new OrderConfirmationMessage(
            notification.OrderId,
            notification.TotalAmount,
            notification.Items,
            notification.CreatedAt);
    }
}
