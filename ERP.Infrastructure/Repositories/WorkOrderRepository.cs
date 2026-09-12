using ERP.Domain.Entities.Manufacturing;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class WorkOrderRepository : Repository<WorkOrder>, IWorkOrderRepository
{
    public WorkOrderRepository(ApplicationDbContext context) : base(context) { }
    public async Task<WorkOrder?> GetByOrderNumberAsync(string orderNumber) =>
        await _dbSet.FirstOrDefaultAsync(wo => wo.OrderNumber == orderNumber);
    public async Task<IReadOnlyList<WorkOrder>> GetByStatusAsync(WorkOrderStatus status) =>
        await _dbSet.Where(wo => wo.Status == status).ToListAsync();
    public async Task<IReadOnlyList<WorkOrder>> GetByWorkCenterAsync(Guid workCenterId) =>
        await _dbSet.Where(wo => wo.WorkCenterId == workCenterId).ToListAsync();
    public async Task<IReadOnlyList<WorkOrder>> GetPendingOrdersAsync() =>
        await _dbSet.Where(wo => wo.Status == WorkOrderStatus.Planned || wo.Status == WorkOrderStatus.Released).ToListAsync();
}
