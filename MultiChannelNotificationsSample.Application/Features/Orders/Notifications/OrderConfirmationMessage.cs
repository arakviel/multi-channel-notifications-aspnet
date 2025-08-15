using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using System.Globalization;

namespace MultiChannelNotificationsSample.Application.Features.Orders.Notifications;

/// <summary>
/// Повідомлення про підтвердження замовлення
/// </summary>
public class OrderConfirmationMessage : BaseNotification
{
    private readonly int _orderId;
    private readonly decimal _totalAmount;
    private readonly List<OrderItem> _items;
    private readonly DateTime _createdAt;

    public OrderConfirmationMessage(int orderId, decimal totalAmount, List<OrderItem> items, DateTime createdAt)
    {
        _orderId = orderId;
        _totalAmount = totalAmount;
        _items = items;
        _createdAt = createdAt;
    }

    public override string Subject => $"Підтвердження замовлення #{_orderId}";

    public override string Content => 
        $"Ваше замовлення #{_orderId} на суму {_totalAmount:C} прийнято в обробку.";

    public override NotificationPriority Priority => NotificationPriority.High;

    public override List<string> Channels => new() { "email", "sms", "database", "push" };

    public override string ToEmail(INotifiable recipient)
    {
        var itemsHtml = string.Join("", _items.Select(item =>
            $"<tr><td style='padding: 8px; border: 1px solid #ddd;'>{item.Name}</td>" +
            $"<td style='padding: 8px; border: 1px solid #ddd; text-align: center;'>{item.Quantity}</td>" +
            $"<td style='padding: 8px; border: 1px solid #ddd; text-align: right;'>{item.Price:C}</td>" +
            $"<td style='padding: 8px; border: 1px solid #ddd; text-align: right;'>{item.Total:C}</td></tr>"));

        return $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #2196F3; color: white; padding: 20px; text-align: center; }}
                    .content {{ padding: 20px; background-color: #f9f9f9; }}
                    .order-table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
                    .order-table th {{ background-color: #2196F3; color: white; padding: 12px; text-align: left; }}
                    .order-table td {{ padding: 8px; border: 1px solid #ddd; }}
                    .total-row {{ background-color: #e3f2fd; font-weight: bold; }}
                    .footer {{ padding: 20px; text-align: center; color: #666; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>🛒 Дякуємо за ваше замовлення!</h1>
                    </div>
                    <div class='content'>
                        <p>Вітаємо, <strong>{recipient.Name}</strong>!</p>
                        <p>Замовлення <strong>#{_orderId}</strong> успішно прийнято в обробку.</p>
                        <p><strong>Дата замовлення:</strong> {_createdAt:dd.MM.yyyy о HH:mm}</p>

                        <h3>Деталі замовлення:</h3>
                        <table class='order-table'>
                            <thead>
                                <tr>
                                    <th>Товар</th>
                                    <th style='text-align: center;'>Кількість</th>
                                    <th style='text-align: right;'>Ціна</th>
                                    <th style='text-align: right;'>Сума</th>
                                </tr>
                            </thead>
                            <tbody>
                                {itemsHtml}
                                <tr class='total-row'>
                                    <td colspan='3' style='text-align: right; padding: 12px;'>
                                        <strong>Загальна сума:</strong>
                                    </td>
                                    <td style='text-align: right; padding: 12px;'>
                                        <strong>{_totalAmount:C}</strong>
                                    </td>
                                </tr>
                            </tbody>
                        </table>

                        <p>Ми повідомимо вас про статус замовлення на кожному етапі обробки.</p>
                        <p>Очікуваний час доставки: 2-3 робочі дні.</p>
                    </div>
                    <div class='footer'>
                        <p>З повагою,<br><strong>Команда інтернет-магазину</strong></p>
                    </div>
                </div>
            </body>
            </html>";
    }

    public override string ToSms(INotifiable recipient)
    {
        return $"Замовлення #{_orderId} на суму {_totalAmount:C} прийнято. Очікуваний час доставки: 2-3 дні. Дякуємо!";
    }

    public override string ToTelegram(INotifiable recipient)
    {
        var itemsList = string.Join("\n", _items.Select(item => 
            $"• {item.Name} - {item.Quantity} шт. × {item.Price:C} = {item.Total:C}"));

        return $"🛒 *Підтвердження замовлення #{_orderId}*\n\n" +
               $"Вітаємо, {recipient.Name}!\n\n" +
               $"Ваше замовлення успішно прийнято в обробку.\n\n" +
               $"📅 Дата: `{_createdAt:dd.MM.yyyy о HH:mm}`\n\n" +
               $"📦 *Товари:*\n{itemsList}\n\n" +
               $"💰 *Загальна сума:* `{_totalAmount:C}`\n\n" +
               $"🚚 Очікуваний час доставки: 2-3 робочі дні\n\n" +
               $"Ми повідомимо вас про статус замовлення!";
    }

    public override object ToPush(INotifiable recipient)
    {
        return new
        {
            title = Subject,
            body = $"Замовлення на суму {_totalAmount:C} прийнято в обробку",
            icon = "order_icon",
            click_action = $"OPEN_ORDER_{_orderId}",
            data = new
            {
                order_id = _orderId,
                total_amount = _totalAmount,
                items_count = _items.Count,
                notification_type = "order_confirmation"
            }
        };
    }

    public override string ToSlack(INotifiable recipient)
    {
        var itemsList = string.Join("\n", _items.Select(item => 
            $"• {item.Name} - {item.Quantity} шт. × {item.Price:C} = {item.Total:C}"));

        return $":shopping_cart: *Підтвердження замовлення #{_orderId}*\n\n" +
               $"Вітаємо, {recipient.Name}!\n\n" +
               $"Ваше замовлення успішно прийнято в обробку.\n\n" +
               $":calendar: Дата: {_createdAt:dd.MM.yyyy о HH:mm}\n\n" +
               $":package: *Товари:*\n{itemsList}\n\n" +
               $":moneybag: *Загальна сума:* {_totalAmount:C}\n\n" +
               $":truck: Очікуваний час доставки: 2-3 робочі дні";
    }
}
