using ERP.Domain.Common;
using ERP.Domain.Entities.Inventory;

namespace ERP.Domain.Events;

public class StockLowEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Stock Stock { get; }
    public decimal CurrentQuantity { get; }
    public decimal ReorderLevel { get; }
    public StockLowEvent(Stock stock, decimal currentQuantity, decimal reorderLevel)
    {
        Stock = stock;
        CurrentQuantity = currentQuantity;
        ReorderLevel = reorderLevel;
    }
}
