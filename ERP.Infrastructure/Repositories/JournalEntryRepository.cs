using ERP.Domain.Entities.Finance;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class JournalEntryRepository : Repository<JournalEntry>, IJournalEntryRepository
{
    public JournalEntryRepository(ApplicationDbContext context) : base(context) { }
    public async Task<JournalEntry?> GetByEntryNumberAsync(string entryNumber) =>
        await _dbSet.FirstOrDefaultAsync(je => je.EntryNumber == entryNumber);
    public async Task<IReadOnlyList<JournalEntry>> GetByDateRangeAsync(DateTime startDate, DateTime endDate) =>
        await _dbSet.Where(je => je.EntryDate >= startDate && je.EntryDate <= endDate).ToListAsync();
    public async Task<IReadOnlyList<JournalEntry>> GetByStatusAsync(JournalEntryStatus status) =>
        await _dbSet.Where(je => je.Status == status).ToListAsync();
    public async Task<IReadOnlyList<JournalEntry>> GetByAccountAsync(Guid accountId) =>
        await _dbSet.Where(je => je.Lines.Any(l => l.AccountId == accountId)).ToListAsync();
}
