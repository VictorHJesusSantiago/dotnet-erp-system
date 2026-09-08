using ERP.Domain.Entities.Manufacturing;
using MediatR;

namespace ERP.Application.DTOs.Manufacturing;

public class CreateQualityControlCommand : IRequest<Guid>
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public QualityControlType Type { get; set; }
    public Guid? WorkOrderId { get; set; }
    public decimal SampleSize { get; set; }
    public string? InspectorId { get; set; }
    public string Notes { get; set; } = string.Empty;
}
