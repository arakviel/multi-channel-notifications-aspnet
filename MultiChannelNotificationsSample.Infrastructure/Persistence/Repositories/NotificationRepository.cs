using Microsoft.EntityFrameworkCore;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;
using MultiChannelNotificationsSample.Domain.ValueObjects;

namespace MultiChannelNotificationsSample.Infrastructure.Persistence.Repositories;

/// <summary>
/// Реалізація репозиторію для повідомлень з використанням Entity Framework
/// </summary>
public sealed class NotificationRepository : INotificationRepository
{
    private readonly ApplicationDbContext _context;

    public NotificationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<NotificationRequest?> GetByIdAsync(NotificationId id, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRequests
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<NotificationRequest>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRequests
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(NotificationRequest entity, CancellationToken cancellationToken = default)
    {
        await _context.NotificationRequests.AddAsync(entity, cancellationToken);
    }

    public Task UpdateAsync(NotificationRequest entity, CancellationToken cancellationToken = default)
    {
        _context.NotificationRequests.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(NotificationRequest entity, CancellationToken cancellationToken = default)
    {
        _context.NotificationRequests.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(NotificationId id, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRequests
            .AnyAsync(n => n.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<NotificationRequest>> GetByStatusAsync(NotificationStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRequests
            .Where(n => n.Status == status)
            .OrderBy(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationRequest>> GetByRecipientEmailAsync(string recipientEmail, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRequests
            .Where(n => n.Recipient.Email == recipientEmail)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationRequest>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await _context.NotificationRequests
            .Where(n => n.CreatedAt >= fromDate && n.CreatedAt <= toDate)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountByStatusAsync(NotificationStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .CountAsync(n => n.Status == status, cancellationToken);
    }
}
