using MediatR;

namespace ERP.Application.Features.ProjectManagement.Reports.Queries;

public record GetProjectReportsQuery(
    Guid ProjectId,
    string? ReportType = null
) : IRequest<IReadOnlyList<ProjectReportDto>>;

public record GetProjectReportByIdQuery(Guid ReportId) : IRequest<ProjectReportDto>;

public record GetProjectFinancialReportQuery(
    Guid ProjectId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<ProjectFinancialReportDto>;

public record GetProjectResourceReportQuery(
    Guid ProjectId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<ProjectResourceReportDto>;

public record GetProjectProgressReportQuery(Guid ProjectId) : IRequest<ProjectProgressReportDto>;

public class ProjectFinancialReportDto
{
    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public decimal? Budget { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal TotalBilledHours { get; set; }
    public decimal TotalLaborCost { get; set; }
    public decimal TotalCost => TotalExpenses + TotalLaborCost;
    public decimal Profit => (Budget ?? 0) - TotalCost;
    public decimal ProfitMargin => Budget > 0 ? (Profit / Budget.Value) * 100 : 0;
    public List<ChartDataDto> ExpensesByCategory { get; set; } = new();
    public List<ChartDataDto> CostTrend { get; set; } = new();
}

public class ProjectResourceReportDto
{
    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public int TotalResources { get; set; }
    public decimal TotalHoursLogged { get; set; }
    public decimal TotalHoursBudgeted { get; set; }
    public decimal UtilizationRate { get; set; }
    public List<ResourceAllocationDto> Resources { get; set; } = new();
    public List<ChartDataDto> HoursByResource { get; set; } = new();
    public List<ChartDataDto> HoursByWeek { get; set; } = new();
}

public class ResourceAllocationDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal HoursLogged { get; set; }
    public decimal HoursAllocated { get; set; }
    public decimal UtilizationRate { get; set; }
    public decimal CostRate { get; set; }
    public decimal TotalCost => HoursLogged * CostRate;
}

public class ProjectProgressReportDto
{
    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public decimal OverallProgress { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int BlockedTasks { get; set; }
    public List<ChartDataDto> TaskStatusDistribution { get; set; } = new();
    public List<ChartDataDto> MilestoneProgress { get; set; } = new();
    public List<ChartDataDto> BurndownData { get; set; } = new();
}
