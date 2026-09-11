using ERP.Domain.Common;
using ERP.Domain.Entities.Finance;

namespace ERP.Domain.Events;

public class JournalEntryPostedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public JournalEntry JournalEntry { get; }
    public JournalEntryPostedEvent(JournalEntry journalEntry) => JournalEntry = journalEntry;
}
