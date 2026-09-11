using ERP.Domain.Entities.SupplyChain;

namespace ERP.Domain.Interfaces;

public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
{
    Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber);
    Task<IReadOnlyList<PurchaseOrder>> GetBySupplierAsync(Guid supplierId);
    Task<IReadOnlyList<PurchaseOrder>> GetByStatusAsync(PurchaseOrderStatus status);
    Task<IReadOnlyList<PurchaseOrder>> GetPendingOrdersAsync();
}
