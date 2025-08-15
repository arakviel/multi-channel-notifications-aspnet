using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiChannelNotificationsSample.Application.Notifications;
using MultiChannelNotificationsSample.Infrastructure.Notifications;
using System.Text.Json;

namespace MultiChannelNotificationsSample.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфігурація Entity Framework для сутності NotificationLog
/// </summary>
public sealed class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        // Налаштування таблиці
        builder.ToTable("NotificationLogs");

        // Налаштування первинного ключа
        builder.HasKey(nl => nl.Id);
        
        builder.Property(nl => nl.Id)
            .ValueGeneratedOnAdd();

        // Налаштування властивостей
        builder.Property(nl => nl.RecipientId)
            .IsRequired();

        builder.Property(nl => nl.Subject)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(nl => nl.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(nl => nl.Channel)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(nl => nl.Priority)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(nl => nl.IsSuccess)
            .IsRequired();

        builder.Property(nl => nl.ErrorMessage)
            .HasMaxLength(1000);

        builder.Property(nl => nl.ExternalId)
            .HasMaxLength(100);

        builder.Property(nl => nl.CreatedAt)
            .IsRequired();

        builder.Property(nl => nl.SentAt);

        builder.Property(nl => nl.IsRead)
            .IsRequired();

        builder.Property(nl => nl.ReadAt);

        // Налаштування JSON полів
        builder.Property(nl => nl.Data)
            .HasConversion(
                data => JsonSerializer.Serialize(data, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<Dictionary<string, object>>(json, (JsonSerializerOptions?)null) ?? new Dictionary<string, object>())
            .HasColumnType("TEXT");

        builder.Property(nl => nl.Metadata)
            .HasConversion(
                metadata => JsonSerializer.Serialize(metadata, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<Dictionary<string, object>>(json, (JsonSerializerOptions?)null) ?? new Dictionary<string, object>())
            .HasColumnType("TEXT");

        // Індекси для покращення продуктивності
        builder.HasIndex(nl => nl.RecipientId)
            .HasDatabaseName("IX_NotificationLogs_RecipientId");

        builder.HasIndex(nl => nl.Channel)
            .HasDatabaseName("IX_NotificationLogs_Channel");

        builder.HasIndex(nl => nl.CreatedAt)
            .HasDatabaseName("IX_NotificationLogs_CreatedAt");

        builder.HasIndex(nl => nl.IsRead)
            .HasDatabaseName("IX_NotificationLogs_IsRead");

        builder.HasIndex(nl => new { nl.RecipientId, nl.IsRead })
            .HasDatabaseName("IX_NotificationLogs_RecipientId_IsRead");
    }
}
