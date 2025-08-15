using MediatR;

namespace MultiChannelNotificationsSample.Application.Features.Orders.Notifications;

/// <summary>
/// Нотифікація про створення нового замовлення
/// </summary>
public class OrderCreatedNotification : INotification
{
    /// <summary>
    /// Ідентифікатор замовлення
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Ідентифікатор клієнта
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Загальна сума замовлення
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Дата створення замовлення
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Товари в замовленні
    /// </summary>
    public List<OrderItem> Items { get; set; } = new();
}

/// <summary>
/// Товар в замовленні
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Назва товару
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Кількість
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Ціна за одиницю
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Загальна вартість
    /// </summary>
    public decimal Total => Quantity * Price;
}
