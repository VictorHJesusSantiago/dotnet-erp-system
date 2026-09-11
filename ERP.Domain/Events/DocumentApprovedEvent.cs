using ERP.Domain.Common;
using ERP.Domain.Entities.DocumentManagement;

namespace ERP.Domain.Events;

public class DocumentApprovedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Document Document { get; }
    public string ApprovedBy { get; }
    public DocumentApprovedEvent(Document document, string approvedBy)
    {
        Document = document;
        ApprovedBy = approvedBy;
    }
}
