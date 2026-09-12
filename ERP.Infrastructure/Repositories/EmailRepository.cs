using ERP.Domain.Entities.Email;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class EmailRepository : Repository<EmailQueue>, IEmailRepository
{
    public EmailRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<EmailQueue>> GetPendingEmailsAsync() =>
        await _dbSet.Where(e => e.Status == EmailStatus.Pending).OrderBy(e => e.CreatedAt).ToListAsync();
    public async Task<IReadOnlyList<EmailQueue>> GetByStatusAsync(EmailStatus status) =>
        await _dbSet.Where(e => e.Status == status).ToListAsync();
    public async Task<EmailQueue?> GetByMessageIdAsync(string messageId) =>
        await _dbSet.FirstOrDefaultAsync(e => e.MessageId == messageId);
}
