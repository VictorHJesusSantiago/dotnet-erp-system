using ERP.Application.Interfaces;
using ERP.Domain.Entities.Manufacturing;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class WorkOrderService : IWorkOrderService
{
    private readonly IWorkOrderRepository _workOrderRepository;
    public WorkOrderService(IWorkOrderRepository workOrderRepository) => _workOrderRepository = workOrderRepository;
    public async Task<WorkOrder?> GetByIdAsync(Guid id) => await _workOrderRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<WorkOrder>> GetAllAsync() => await _workOrderRepository.GetAllAsync();
    public async Task<WorkOrder> CreateAsync(WorkOrder workOrder) => await _workOrderRepository.AddAsync(workOrder);
    public async Task UpdateAsync(WorkOrder workOrder) => await _workOrderRepository.UpdateAsync(workOrder);
    public async Task DeleteAsync(Guid id) => await _workOrderRepository.DeleteAsync(id);
    public async Task<WorkOrder?> GetByOrderNumberAsync(string orderNumber) =>
        await _workOrderRepository.GetByOrderNumberAsync(orderNumber);
    public async Task StartAsync(Guid id)
    {
        var wo = await _workOrderRepository.GetByIdAsync(id);
        if (wo == null) throw new Exception("Work order not found.");
        wo.Status = WorkOrderStatus.InProgress;
        wo.ActualStartDate = DateTime.UtcNow;
        await _workOrderRepository.UpdateAsync(wo);
    }
    public async Task CompleteAsync(Guid id)
    {
        var wo = await _workOrderRepository.GetByIdAsync(id);
        if (wo == null) throw new Exception("Work order not found.");
        wo.Status = WorkOrderStatus.Completed;
        wo.ActualEndDate = DateTime.UtcNow;
        await _workOrderRepository.UpdateAsync(wo);
        wo.AddDomainEvent(new WorkOrderCompletedEvent(wo));
    }
}
