using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MultiChannelNotificationsSample.Application.Domains.Notifications.Services;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Application.Ports;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Repositories;
using MultiChannelNotificationsSample.Infrastructure.Adapters;
using MultiChannelNotificationsSample.Infrastructure.BackgroundServices;
using MultiChannelNotificationsSample.Infrastructure.Notifications;
using MultiChannelNotificationsSample.Infrastructure.Persistence;
using MultiChannelNotificationsSample.Infrastructure.Persistence.Repositories;

namespace MultiChannelNotificationsSample.Infrastructure;

/// <summary>
/// Розширення для налаштування Dependency Injection для Infrastructure шару
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Додає сервіси Infrastructure шару до контейнера залежностей
    /// </summary>
    /// <param name="services">Колекція сервісів</param>
    /// <returns>Колекція сервісів для подальшого налаштування</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Налаштування Entity Framework
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            // Використовуємо In-Memory базу даних для демонстрації
            // У реальному проєкті тут буде SQL Server, PostgreSQL тощо
            options.UseInMemoryDatabase("NotificationsDb");
        });

        // Реєстрація Unit of Work
        services.AddScoped<IUnitOfWork>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // Реєстрація репозиторіїв
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Реєстрація багатоканальної системи нотифікацій
        services.AddScoped<INotificationManager, NotificationManager>();
        services.AddScoped<INotificationStorage, NotificationStorage>();

        // Реєстрація сервісів черги нотифікацій
        services.AddSingleton<NotificationQueueService>();
        services.AddScoped<INotificationQueueService>(provider => provider.GetRequiredService<NotificationQueueService>());
        services.AddScoped<INotificationProcessor, NotificationProcessor>();

        // Реєстрація фонового сервісу
        services.AddHostedService<NotificationBackgroundService>();

        // Реєстрація каналів нотифікацій
        services.AddScoped<INotificationChannel, EmailNotificationChannel>();
        services.AddScoped<INotificationChannel, SmsNotificationChannel>();
        services.AddScoped<INotificationChannel, TelegramNotificationChannel>();
        services.AddScoped<INotificationChannel, PushNotificationChannel>();
        services.AddScoped<INotificationChannel, DatabaseNotificationChannel>();
        services.AddScoped<INotificationChannel, SlackNotificationChannel>();

        // Реєстрація зовнішніх сервісів
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAdvancedEmailService, EmailService>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IAdvancedSmsService, SmsService>();
        services.AddScoped<ITelegramBotService, TelegramBotService>();
        services.AddScoped<IPushNotificationService, PushNotificationService>();
        services.AddScoped<ISlackService, SlackService>();

        // Реєстрація відправників повідомлень (старі, для зворотної сумісності)
        services.AddScoped<INotificationSender, EmailNotificationSender>();
        services.AddScoped<INotificationSender, SmsNotificationSender>();

        return services;
    }

    /// <summary>
    /// Ініціалізує базу даних (створює схему, додає початкові дані тощо)
    /// </summary>
    /// <param name="serviceProvider">Провайдер сервісів</param>
    /// <returns>Асинхронна задача</returns>
    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Для In-Memory бази даних не потрібно створювати міграції
        // У реальному проєкті тут буде:
        // await context.Database.MigrateAsync();

        await context.Database.EnsureCreatedAsync();
    }
}
