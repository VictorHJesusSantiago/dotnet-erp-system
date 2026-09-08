using MediatR;

namespace ERP.Application.Features.Manufacturing.WorkOrders.Queries;

public record GetWorkOrdersQuery(
    string? SearchTerm = null,
    string? Status = null,
    Guid? ProductId = null,
    Guid? WorkCenterId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<WorkOrderListDto>>;

public record GetWorkOrderByIdQuery(Guid Id) : IRequest<WorkOrderDetailDto>;

public record GetWorkOrderByNumberQuery(string Number) : IRequest<WorkOrderDetailDto>;

public record GetWorkOrderStatisticsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<WorkOrderStatisticsDto>;

public record GetWorkOrderGanttQuery(
    DateTime StartDate,
    DateTime EndDate
) : IRequest<IReadOnlyList<WorkOrderGanttDto>>;

public record ExportWorkOrdersQuery(string Format, List<string>? Columns = null, string? Status = null) : IRequest<byte[]>;

public class WorkOrderListDto
{
    public Guid Id { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSKU { get; set; }
    public int QuantityToProduce { get; set; }
    public int QuantityProduced { get; set; }
    public decimal Progress => QuantityToProduce > 0 ? (decimal)QuantityProduced / QuantityToProduce * 100 : 0;
    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? WorkCenter { get; set; }
    public string? ProductionLine { get; set; }
}

public class WorkOrderDetailDto
{
    public Guid Id { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSKU { get; set; }
    public int QuantityToProduce { get; set; }
    public int QuantityProduced { get; set; }
    public int QuantityScrapped { get; set; }
    public decimal Progress => QuantityToProduce > 0 ? (decimal)QuantityProduced / QuantityToProduce * 100 : 0;
    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public Guid? WorkCenterId { get; set; }
    public string? WorkCenter { get; set; }
    public Guid? ProductionLineId { get; set; }
    public string? ProductionLine { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<WorkOrderOperationDto> Operations { get; set; } = new();
    public List<WorkOrderMaterialDto> Materials { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class WorkOrderOperationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public Guid? WorkCenterId { get; set; }
    public string? WorkCenter { get; set; }
    public decimal? SetupTime { get; set; }
    public decimal? RunTime { get; set; }
    public decimal? ActualSetupTime { get; set; }
    public decimal? ActualRunTime { get; set; }
    public int QuantityProcessed { get; set; }
    public int QuantityScrapped { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Instructions { get; set; }
}

public class WorkOrderMaterialDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSKU { get; set; }
    public decimal RequiredQuantity { get; set; }
    public decimal ConsumedQuantity { get; set; }
    public decimal RemainingQuantity => RequiredQuantity - ConsumedQuantity;
    public string? BatchNumber { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class WorkOrderStatisticsDto
{
    public int TotalWorkOrders { get; set; }
    public int PlannedWorkOrders { get; set; }
    public int InProgressWorkOrders { get; set; }
    public int CompletedWorkOrders { get; set; }
    public int CancelledWorkOrders { get; set; }
    public decimal OnTimeDeliveryRate { get; set; }
    public decimal AverageCompletionTime { get; set; }
    public decimal TotalQuantityProduced { get; set; }
    public decimal TotalQuantityScrapped { get; set; }
    public decimal ScrapRate { get; set; }
    public List<ChartDataDto> WorkOrdersByMonth { get; set; } = new();
    public List<ChartDataDto> WorkOrdersByStatus { get; set; } = new();
}

public class WorkOrderGanttDto
{
    public Guid Id { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Progress { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? WorkCenter { get; set; }
}
