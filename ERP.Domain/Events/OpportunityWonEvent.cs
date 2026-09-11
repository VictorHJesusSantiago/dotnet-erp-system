using ERP.Domain.Common;
using ERP.Domain.Entities.CRM;

namespace ERP.Domain.Events;

public class OpportunityWonEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Opportunity Opportunity { get; }
    public decimal Revenue { get; }
    public OpportunityWonEvent(Opportunity opportunity, decimal revenue)
    {
        Opportunity = opportunity;
        Revenue = revenue;
    }
}
