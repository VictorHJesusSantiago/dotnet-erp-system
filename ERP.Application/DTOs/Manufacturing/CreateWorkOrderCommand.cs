using ERP.Domain.Entities.Manufacturing;
using MediatR;

namespace ERP.Application.DTOs.Manufacturing;

public class CreateWorkOrderCommand : IRequest<Guid>
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal PlannedQuantity { get; set; }
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public Guid BOMId { get; set; }
    public Guid? WorkCenterId { get; set; }
    public WorkOrderPriority Priority { get; set; }
    public string? AssignedTo { get; set; }
    public string Notes { get; set; } = string.Empty;
}
