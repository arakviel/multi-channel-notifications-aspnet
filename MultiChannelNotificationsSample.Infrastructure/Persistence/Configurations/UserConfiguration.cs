using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using System.Text.Json;

namespace MultiChannelNotificationsSample.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфігурація Entity Framework для сутності User
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Налаштування таблиці
        builder.ToTable("Users");

        // Налаштування первинного ключа
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Id)
            .HasConversion(
                id => id.Value,
                value => UserId.From(value))
            .ValueGeneratedNever();

        // Налаштування властивостей
        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Email)
            .HasMaxLength(255);

        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(u => u.TelegramChatId)
            .HasMaxLength(50);

        builder.Property(u => u.PushToken)
            .HasMaxLength(500);

        builder.Property(u => u.SlackUserId)
            .HasMaxLength(50);

        builder.Property(u => u.Age)
            .IsRequired();

        builder.Property(u => u.RegisteredAt)
            .IsRequired();

        builder.Property(u => u.IsActive)
            .IsRequired();

        // Налаштування NotificationPreferences як JSON
        builder.Property(u => u.NotificationPreferences)
            .HasConversion(
                preferences => JsonSerializer.Serialize(preferences, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<NotificationPreferences>(json, (JsonSerializerOptions?)null) ?? new NotificationPreferences())
            .HasColumnType("TEXT");

        // Ігноруємо доменні події (вони не зберігаються в БД)
        builder.Ignore(u => u.DomainEvents);

        // Індекси для покращення продуктивності
        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL")
            .HasDatabaseName("IX_Users_Email");

        builder.HasIndex(u => u.IsActive)
            .HasDatabaseName("IX_Users_IsActive");

        builder.HasIndex(u => u.RegisteredAt)
            .HasDatabaseName("IX_Users_RegisteredAt");
    }
}
