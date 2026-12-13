using ERP.Application.Interfaces;
using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    public PurchaseOrderService(IPurchaseOrderRepository purchaseOrderRepository) => _purchaseOrderRepository = purchaseOrderRepository;
    public async Task<PurchaseOrder?> GetByIdAsync(Guid id) => await _purchaseOrderRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync() => await _purchaseOrderRepository.GetAllAsync();
    public async Task<PurchaseOrder> CreateAsync(PurchaseOrder purchaseOrder)
    {
        purchaseOrder.Status = PurchaseOrderStatus.Draft;
        purchaseOrder.SubTotal = purchaseOrder.Items.Sum(i => i.LineTotal);
        purchaseOrder.TotalAmount = purchaseOrder.SubTotal + purchaseOrder.TaxAmount - purchaseOrder.DiscountAmount + purchaseOrder.ShippingCost;
        var result = await _purchaseOrderRepository.AddAsync(purchaseOrder);
        result.AddDomainEvent(new PurchaseOrderCreatedEvent(result));
        return result;
    }
    public async Task UpdateAsync(PurchaseOrder purchaseOrder) => await _purchaseOrderRepository.UpdateAsync(purchaseOrder);
    public async Task DeleteAsync(Guid id) => await _purchaseOrderRepository.DeleteAsync(id);
    public async Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber) =>
        await _purchaseOrderRepository.GetByOrderNumberAsync(orderNumber);
    public async Task ApproveAsync(Guid id, string approvedBy)
    {
        var order = await _purchaseOrderRepository.GetByIdAsync(id);
        if (order == null) throw new Exception("Purchase order not found.");
        if (!string.IsNullOrWhiteSpace(order.CreatedBy)
            && string.Equals(order.CreatedBy, approvedBy, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The creator cannot approve the same purchase order.");

        order.Status = PurchaseOrderStatus.Approved;
        order.ApprovedBy = approvedBy;
        order.ApprovedAt = DateTime.UtcNow;
        await _purchaseOrderRepository.UpdateAsync(order);
    }
    public async Task ReceiveAsync(Guid id, Guid goodsReceiptId)
    {
        var order = await _purchaseOrderRepository.GetByIdAsync(id);
        if (order == null) throw new Exception("Purchase order not found.");
        order.Status = PurchaseOrderStatus.Received;
        order.ReceivedAt = DateTime.UtcNow;
        await _purchaseOrderRepository.UpdateAsync(order);
    }
}
