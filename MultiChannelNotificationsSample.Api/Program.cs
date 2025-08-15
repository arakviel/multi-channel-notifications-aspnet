using FluentValidation;
using MediatR;
using MultiChannelNotificationsSample.Api.Endpoints;
using MultiChannelNotificationsSample.Application.Features.Notifications.Commands.CreateNotification;
using MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetAllNotifications;
using MultiChannelNotificationsSample.Application.Features.Notifications.Queries.GetNotificationById;
using MultiChannelNotificationsSample.Application.Services;
using MultiChannelNotificationsSample.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Додаємо сервіси до контейнера
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() {
        Title = "Multi-Channel Notifications API",
        Version = "v1",
        Description = "API для управління багатоканальними повідомленнями з використанням Hexagonal архітектури та DDD"
    });
});

// Додаємо MediatR для CQRS
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateNotificationCommand).Assembly);
});

// Додаємо FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(CreateNotificationCommandValidator).Assembly);

// Додаємо Infrastructure сервіси
builder.Services.AddInfrastructure();

// Додаємо Application сервіси
builder.Services.AddScoped<NotificationService>();

// Додаємо CORS для розробки
builder.Services.AddCors(options =>
{
    options.AddPolicy("Development", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Налаштовуємо логування
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

if (builder.Environment.IsDevelopment())
{
    builder.Logging.SetMinimumLevel(LogLevel.Information);
}
else
{
    builder.Logging.SetMinimumLevel(LogLevel.Warning);
}

var app = builder.Build();

// Ініціалізуємо базу даних
await app.Services.InitializeDatabaseAsync();

// Налаштовуємо HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Multi-Channel Notifications API v1");
        c.RoutePrefix = string.Empty; // Swagger UI на кореневому шляху
    });
    app.UseCors("Development");
}

app.UseHttpsRedirection();

// Мапимо Minimal API endpoints
app.MapUsersEndpoints();
app.MapNotificationsEndpoints();

// Мапимо старі API endpoints (для зворотної сумісності)
app.MapNotificationEndpoints();

app.Run();