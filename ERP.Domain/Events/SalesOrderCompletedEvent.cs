using ERP.Domain.Common;
using ERP.Domain.Entities.Sales;

namespace ERP.Domain.Events;

public class SalesOrderCompletedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public SalesOrder SalesOrder { get; }
    public SalesOrderCompletedEvent(SalesOrder salesOrder) => SalesOrder = salesOrder;
}
