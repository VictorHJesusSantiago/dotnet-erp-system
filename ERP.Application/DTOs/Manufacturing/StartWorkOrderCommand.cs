using MediatR;

namespace ERP.Application.DTOs.Manufacturing;

public class StartWorkOrderCommand : IRequest<Unit>
{
    public Guid WorkOrderId { get; set; }
}
