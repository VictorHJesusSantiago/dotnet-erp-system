using ERP.Domain.Entities.Notification;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<Notification>> GetByUserIdAsync(string userId) =>
        await _dbSet.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
    public async Task<IReadOnlyList<Notification>> GetUnreadByUserIdAsync(string userId) =>
        await _dbSet.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
    public async Task<int> GetUnreadCountAsync(string userId) =>
        await _dbSet.CountAsync(n => n.UserId == userId && !n.IsRead);
}
