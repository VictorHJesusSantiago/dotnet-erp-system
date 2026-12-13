using ERP.Domain.Entities.SupplyChain;

namespace ERP.Application.Interfaces;

public interface IPurchaseOrderService
{
    Task<PurchaseOrder?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<PurchaseOrder>> GetAllAsync();
    Task<PurchaseOrder> CreateAsync(PurchaseOrder purchaseOrder);
    Task UpdateAsync(PurchaseOrder purchaseOrder);
    Task DeleteAsync(Guid id);
    Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber);
    Task ApproveAsync(Guid id, string approvedBy);
    Task ReceiveAsync(Guid id, Guid goodsReceiptId);
}
