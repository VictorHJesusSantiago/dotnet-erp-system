using ERP.Domain.Entities.Sales;

namespace ERP.Application.Interfaces;

public interface ISalesOrderService
{
    Task<SalesOrder?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<SalesOrder>> GetAllAsync();
    Task<SalesOrder> CreateAsync(SalesOrder salesOrder);
    Task UpdateAsync(SalesOrder salesOrder);
    Task DeleteAsync(Guid id);
    Task<SalesOrder?> GetByOrderNumberAsync(string orderNumber);
    Task ApproveAsync(Guid id, string approvedBy);
    Task ShipAsync(Guid id);
    Task CompleteAsync(Guid id);
}
