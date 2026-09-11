using ERP.Domain.Entities.Manufacturing;

namespace ERP.Domain.Interfaces;

public interface IWorkOrderRepository : IRepository<WorkOrder>
{
    Task<WorkOrder?> GetByOrderNumberAsync(string orderNumber);
    Task<IReadOnlyList<WorkOrder>> GetByStatusAsync(WorkOrderStatus status);
    Task<IReadOnlyList<WorkOrder>> GetByWorkCenterAsync(Guid workCenterId);
    Task<IReadOnlyList<WorkOrder>> GetPendingOrdersAsync();
}
