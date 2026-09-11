using ERP.Domain.Common;
using ERP.Domain.Entities.Manufacturing;

namespace ERP.Domain.Events;

public class WorkOrderCompletedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public WorkOrder WorkOrder { get; }
    public WorkOrderCompletedEvent(WorkOrder workOrder) => WorkOrder = workOrder;
}
