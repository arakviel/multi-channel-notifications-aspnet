using Microsoft.EntityFrameworkCore;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Infrastructure.Notifications;
using MultiChannelNotificationsSample.Infrastructure.Persistence.Configurations;

namespace MultiChannelNotificationsSample.Infrastructure.Persistence;

/// <summary>
/// Контекст бази даних для додатку
/// </summary>
public sealed class ApplicationDbContext : DbContext, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Набір запитів на нотифікації
    /// </summary>
    public DbSet<NotificationRequest> NotificationRequests => Set<NotificationRequest>();

    /// <summary>
    /// Набір користувачів
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Набір логів нотифікацій
    /// </summary>
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Застосовуємо конфігурації сутностей
        modelBuilder.ApplyConfiguration(new NotificationRequestConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new NotificationLogConfiguration());
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (Database.CurrentTransaction is null)
        {
            await Database.BeginTransactionAsync(cancellationToken);
        }
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (Database.CurrentTransaction is not null)
        {
            await Database.CurrentTransaction.CommitAsync(cancellationToken);
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (Database.CurrentTransaction is not null)
        {
            await Database.CurrentTransaction.RollbackAsync(cancellationToken);
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Публікуємо доменні події перед збереженням
        await PublishDomainEventsAsync(cancellationToken);
        
        return await base.SaveChangesAsync(cancellationToken);
    }

    private Task PublishDomainEventsAsync(CancellationToken cancellationToken)
    {
        var entities = ChangeTracker
            .Entries<Entity<NotificationId>>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entities
            .SelectMany(e => e.DomainEvents)
            .ToList();

        // Очищаємо події після отримання
        entities.ForEach(e => e.ClearDomainEvents());

        // Тут можна додати логіку для публікації доменних подій
        // Наприклад, через MediatR або інший механізм
        foreach (var domainEvent in domainEvents)
        {
            // TODO: Публікувати доменну подію
            // await _mediator.Publish(domainEvent, cancellationToken);
        }

        return Task.CompletedTask;
    }
}
