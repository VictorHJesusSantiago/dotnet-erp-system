using ERP.Domain.Entities.Finance;

namespace ERP.Domain.Interfaces;

public interface IJournalEntryRepository : IRepository<JournalEntry>
{
    Task<JournalEntry?> GetByEntryNumberAsync(string entryNumber);
    Task<IReadOnlyList<JournalEntry>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<JournalEntry>> GetByStatusAsync(JournalEntryStatus status);
    Task<IReadOnlyList<JournalEntry>> GetByAccountAsync(Guid accountId);
}
