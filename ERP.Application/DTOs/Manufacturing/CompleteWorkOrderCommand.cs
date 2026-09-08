using MediatR;

namespace ERP.Application.DTOs.Manufacturing;

public class CompleteWorkOrderCommand : IRequest<Unit>
{
    public Guid WorkOrderId { get; set; }
    public decimal CompletedQuantity { get; set; }
    public decimal ScrapQuantity { get; set; }
    public string? Notes { get; set; }
}
