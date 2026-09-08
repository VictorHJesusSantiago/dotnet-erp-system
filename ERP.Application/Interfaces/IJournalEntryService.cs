using ERP.Domain.Entities.Finance;

namespace ERP.Application.Interfaces;

public interface IJournalEntryService
{
    Task<JournalEntry?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<JournalEntry>> GetAllAsync();
    Task<JournalEntry> CreateAsync(JournalEntry journalEntry);
    Task UpdateAsync(JournalEntry journalEntry);
    Task DeleteAsync(Guid id);
    Task<JournalEntry?> GetByEntryNumberAsync(string entryNumber);
    Task ApproveAsync(Guid id, string approvedBy);
    Task PostAsync(Guid id);
}
