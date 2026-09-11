using ERP.Domain.Common;
using ERP.Domain.Entities.SupplyChain;

namespace ERP.Domain.Events;

public class PurchaseOrderCreatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public PurchaseOrder PurchaseOrder { get; }
    public PurchaseOrderCreatedEvent(PurchaseOrder purchaseOrder) => PurchaseOrder = purchaseOrder;
}
