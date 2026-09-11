using ERP.Domain.Common;
using ERP.Domain.Entities.CRM;

namespace ERP.Domain.Events;

public class LeadConvertedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Lead Lead { get; }
    public Guid? CustomerId { get; }
    public Guid? OpportunityId { get; }
    public LeadConvertedEvent(Lead lead, Guid? customerId = null, Guid? opportunityId = null)
    {
        Lead = lead;
        CustomerId = customerId;
        OpportunityId = opportunityId;
    }
}
