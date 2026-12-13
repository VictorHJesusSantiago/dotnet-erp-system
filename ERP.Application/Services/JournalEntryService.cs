using ERP.Application.Interfaces;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class JournalEntryService : IJournalEntryService
{
    private readonly IJournalEntryRepository _journalEntryRepository;
    public JournalEntryService(IJournalEntryRepository journalEntryRepository) => _journalEntryRepository = journalEntryRepository;
    public async Task<JournalEntry?> GetByIdAsync(Guid id) => await _journalEntryRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<JournalEntry>> GetAllAsync() => await _journalEntryRepository.GetAllAsync();
    public async Task<JournalEntry> CreateAsync(JournalEntry journalEntry)
    {
        journalEntry.TotalDebit = journalEntry.Lines.Sum(l => l.DebitAmount);
        journalEntry.TotalCredit = journalEntry.Lines.Sum(l => l.CreditAmount);
        if (journalEntry.TotalDebit != journalEntry.TotalCredit)
            throw new InvalidOperationException("Debit and credit totals must match.");
        return await _journalEntryRepository.AddAsync(journalEntry);
    }
    public async Task UpdateAsync(JournalEntry journalEntry) => await _journalEntryRepository.UpdateAsync(journalEntry);
    public async Task DeleteAsync(Guid id) => await _journalEntryRepository.DeleteAsync(id);
    public async Task<JournalEntry?> GetByEntryNumberAsync(string entryNumber) =>
        await _journalEntryRepository.GetByEntryNumberAsync(entryNumber);
    public async Task ApproveAsync(Guid id, string approvedBy)
    {
        var entry = await _journalEntryRepository.GetByIdAsync(id);
        if (entry == null) throw new Exception("Journal entry not found.");
        if (!string.IsNullOrWhiteSpace(entry.CreatedBy)
            && string.Equals(entry.CreatedBy, approvedBy, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The creator cannot approve the same journal entry.");

        entry.Status = JournalEntryStatus.Approved;
        entry.ApprovedBy = approvedBy;
        entry.ApprovedAt = DateTime.UtcNow;
        await _journalEntryRepository.UpdateAsync(entry);
    }
    public async Task PostAsync(Guid id)
    {
        var entry = await _journalEntryRepository.GetByIdAsync(id);
        if (entry == null) throw new Exception("Journal entry not found.");
        if (entry.Status != JournalEntryStatus.Approved)
            throw new InvalidOperationException("Only approved entries can be posted.");
        entry.Status = JournalEntryStatus.Posted;
        await _journalEntryRepository.UpdateAsync(entry);
    }
}
