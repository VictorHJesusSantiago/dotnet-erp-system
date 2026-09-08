using MediatR;

namespace ERP.Application.Features.Manufacturing.WorkOrders.Commands;

public record CreateWorkOrderCommand(
    string WorkOrderNumber,
    Guid ProductId,
    int QuantityToProduce,
    DateTime? PlannedStartDate,
    DateTime? PlannedEndDate,
    Guid? WorkCenterId,
    Guid? ProductionLineId,
    string? Notes
) : IRequest<Guid>;

public record UpdateWorkOrderCommand(
    Guid Id,
    DateTime? PlannedStartDate,
    DateTime? PlannedEndDate,
    int? QuantityToProduce,
    string? Notes
) : IRequest<Unit>;

public record DeleteWorkOrderCommand(Guid Id) : IRequest<Unit>;

public record StartWorkOrderCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record PauseWorkOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ResumeWorkOrderCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record CompleteWorkOrderCommand(
    Guid Id,
    int QuantityProduced,
    int QuantityScrapped,
    string? Notes
) : IRequest<Unit>;

public record CancelWorkOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record CloseWorkOrderCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record AddWorkOrderOperationCommand(
    Guid WorkOrderId,
    string Name,
    int Sequence,
    Guid? WorkCenterId,
    decimal? SetupTime,
    decimal? RunTime,
    string? Instructions
) : IRequest<Guid>;

public record CompleteWorkOrderOperationCommand(
    Guid OperationId,
    decimal ActualSetupTime,
    decimal ActualRunTime,
    int QuantityProcessed,
    int QuantityScrapped,
    string? Notes
) : IRequest<Unit>;

public record AddWorkOrderMaterialCommand(
    Guid WorkOrderId,
    Guid ProductId,
    decimal RequiredQuantity,
    string? Notes
) : IRequest<Guid>;

public record ConsumeWorkOrderMaterialCommand(
    Guid MaterialId,
    decimal ConsumedQuantity,
    string? BatchNumber,
    string? Notes
) : IRequest<Unit>;
