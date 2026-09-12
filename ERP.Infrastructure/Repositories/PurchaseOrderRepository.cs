using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class PurchaseOrderRepository : Repository<PurchaseOrder>, IPurchaseOrderRepository
{
    public PurchaseOrderRepository(ApplicationDbContext context) : base(context) { }
    public async Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber) =>
        await _dbSet.FirstOrDefaultAsync(po => po.OrderNumber == orderNumber);
    public async Task<IReadOnlyList<PurchaseOrder>> GetBySupplierAsync(Guid supplierId) =>
        await _dbSet.Where(po => po.SupplierId == supplierId).ToListAsync();
    public async Task<IReadOnlyList<PurchaseOrder>> GetByStatusAsync(PurchaseOrderStatus status) =>
        await _dbSet.Where(po => po.Status == status).ToListAsync();
    public async Task<IReadOnlyList<PurchaseOrder>> GetPendingOrdersAsync() =>
        await _dbSet.Where(po => po.Status == PurchaseOrderStatus.Approved || po.Status == PurchaseOrderStatus.PartiallyReceived).ToListAsync();
}
