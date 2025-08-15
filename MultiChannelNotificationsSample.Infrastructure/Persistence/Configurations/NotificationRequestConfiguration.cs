using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфігурація Entity Framework для сутності NotificationRequest
/// </summary>
public sealed class NotificationRequestConfiguration : IEntityTypeConfiguration<NotificationRequest>
{
    public void Configure(EntityTypeBuilder<NotificationRequest> builder)
    {
        // Налаштування таблиці
        builder.ToTable("NotificationRequests");

        // Налаштування первинного ключа
        builder.HasKey(n => n.Id);
        
        builder.Property(n => n.Id)
            .HasConversion(
                id => id.Value,
                value => NotificationId.From(value))
            .ValueGeneratedOnAdd();

        // Налаштування властивостей
        builder.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(n => n.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(n => n.CreatedAt)
            .IsRequired();

        builder.Property(n => n.SentAt);

        // Налаштування Recipient як owned entity
        builder.OwnsOne(n => n.Recipient, recipient =>
        {
            recipient.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("RecipientName");

            recipient.Property(r => r.Email)
                .HasMaxLength(255)
                .HasColumnName("RecipientEmail");

            recipient.Property(r => r.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("RecipientPhoneNumber");
        });

        // Ігноруємо доменні події (вони не зберігаються в БД)
        builder.Ignore(n => n.DomainEvents);

        // Індекси для покращення продуктивності
        builder.HasIndex(n => n.Status)
            .HasDatabaseName("IX_NotificationRequests_Status");

        builder.HasIndex(n => n.CreatedAt)
            .HasDatabaseName("IX_NotificationRequests_CreatedAt");
    }
}
