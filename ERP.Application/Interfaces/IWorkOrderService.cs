using ERP.Domain.Entities.Manufacturing;

namespace ERP.Application.Interfaces;

public interface IWorkOrderService
{
    Task<WorkOrder?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<WorkOrder>> GetAllAsync();
    Task<WorkOrder> CreateAsync(WorkOrder workOrder);
    Task UpdateAsync(WorkOrder workOrder);
    Task DeleteAsync(Guid id);
    Task<WorkOrder?> GetByOrderNumberAsync(string orderNumber);
    Task StartAsync(Guid id);
    Task CompleteAsync(Guid id);
}
