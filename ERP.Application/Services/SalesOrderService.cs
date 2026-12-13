using ERP.Application.Interfaces;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Events;
using ERP.Domain.Exceptions;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class SalesOrderService : ISalesOrderService
{
    private readonly ISalesOrderRepository _salesOrderRepository;
    public SalesOrderService(ISalesOrderRepository salesOrderRepository) => _salesOrderRepository = salesOrderRepository;
    public async Task<SalesOrder?> GetByIdAsync(Guid id) => await _salesOrderRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<SalesOrder>> GetAllAsync() => await _salesOrderRepository.GetAllAsync();
    public async Task<SalesOrder> CreateAsync(SalesOrder salesOrder)
    {
        salesOrder.Status = SalesOrderStatus.Draft;
        salesOrder.SubTotal = salesOrder.Items.Sum(i => i.LineTotal);
        salesOrder.TaxAmount = salesOrder.Items.Sum(i => i.TaxAmount);
        salesOrder.TotalAmount = salesOrder.SubTotal + salesOrder.TaxAmount - salesOrder.DiscountAmount + salesOrder.ShippingCost;
        var result = await _salesOrderRepository.AddAsync(salesOrder);
        result.AddDomainEvent(new SalesOrderCreatedEvent(result));
        return result;
    }
    public async Task UpdateAsync(SalesOrder salesOrder) => await _salesOrderRepository.UpdateAsync(salesOrder);
    public async Task DeleteAsync(Guid id) => await _salesOrderRepository.DeleteAsync(id);
    public async Task<SalesOrder?> GetByOrderNumberAsync(string orderNumber) =>
        await _salesOrderRepository.GetByOrderNumberAsync(orderNumber);
    public async Task ApproveAsync(Guid id, string approvedBy)
    {
        var order = await _salesOrderRepository.GetByIdAsync(id);
        if (order == null) throw new SalesOrderNotFoundException(id.ToString());
        if (!string.IsNullOrWhiteSpace(order.CreatedBy)
            && string.Equals(order.CreatedBy, approvedBy, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The creator cannot approve the same sales order.");

        order.Status = SalesOrderStatus.Confirmed;
        order.ApprovedBy = approvedBy;
        order.ApprovedAt = DateTime.UtcNow;
        await _salesOrderRepository.UpdateAsync(order);
    }
    public async Task ShipAsync(Guid id)
    {
        var order = await _salesOrderRepository.GetByIdAsync(id);
        if (order == null) throw new SalesOrderNotFoundException(id.ToString());
        order.Status = SalesOrderStatus.Shipped;
        order.ShippedDate = DateTime.UtcNow;
        await _salesOrderRepository.UpdateAsync(order);
    }
    public async Task CompleteAsync(Guid id)
    {
        var order = await _salesOrderRepository.GetByIdAsync(id);
        if (order == null) throw new SalesOrderNotFoundException(id.ToString());
        order.Status = SalesOrderStatus.Completed;
        await _salesOrderRepository.UpdateAsync(order);
        order.AddDomainEvent(new SalesOrderCompletedEvent(order));
    }
}
