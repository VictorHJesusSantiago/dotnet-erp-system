using ERP.Domain.Common;
using ERP.Domain.Entities.Inventory;

namespace ERP.Domain.Events;

public class StockMovementCreatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public StockMovement StockMovement { get; }
    public StockMovementCreatedEvent(StockMovement stockMovement) => StockMovement = stockMovement;
}
