using ERP.Domain.Entities.Sales;

namespace ERP.Domain.Interfaces;

public interface ISalesOrderRepository : IRepository<SalesOrder>
{
    Task<SalesOrder?> GetByOrderNumberAsync(string orderNumber);
    Task<IReadOnlyList<SalesOrder>> GetByCustomerAsync(Guid customerId);
    Task<IReadOnlyList<SalesOrder>> GetByStatusAsync(SalesOrderStatus status);
    Task<IReadOnlyList<SalesOrder>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
