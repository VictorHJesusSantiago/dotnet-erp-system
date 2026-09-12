using ERP.Domain.Entities.Sales;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class SalesOrderRepository : Repository<SalesOrder>, ISalesOrderRepository
{
    public SalesOrderRepository(ApplicationDbContext context) : base(context) { }
    public async Task<SalesOrder?> GetByOrderNumberAsync(string orderNumber) =>
        await _dbSet.FirstOrDefaultAsync(so => so.OrderNumber == orderNumber);
    public async Task<IReadOnlyList<SalesOrder>> GetByCustomerAsync(Guid customerId) =>
        await _dbSet.Where(so => so.CustomerId == customerId).ToListAsync();
    public async Task<IReadOnlyList<SalesOrder>> GetByStatusAsync(SalesOrderStatus status) =>
        await _dbSet.Where(so => so.Status == status).ToListAsync();
    public async Task<IReadOnlyList<SalesOrder>> GetByDateRangeAsync(DateTime startDate, DateTime endDate) =>
        await _dbSet.Where(so => so.OrderDate >= startDate && so.OrderDate <= endDate).ToListAsync();
}
