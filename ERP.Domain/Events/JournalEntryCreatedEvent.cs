using ERP.Domain.Common;
using ERP.Domain.Entities.Finance;

namespace ERP.Domain.Events;

public class JournalEntryCreatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public JournalEntry JournalEntry { get; }
    public JournalEntryCreatedEvent(JournalEntry journalEntry) => JournalEntry = journalEntry;
}
