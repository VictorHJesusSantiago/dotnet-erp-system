using MediatR;

namespace ERP.Application.Features.Finance.Budgets.Queries;

public record GetBudgetsQuery(
    int? FiscalYear = null,
    string? Status = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<BudgetDto>>;

public record GetBudgetByIdQuery(Guid Id) : IRequest<BudgetDto>;

public record GetBudgetVarianceReportQuery(
    Guid BudgetId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<BudgetVarianceReportDto>;

public record GetBudgetUtilizationQuery(Guid BudgetId) : IRequest<BudgetUtilizationDto>;

public record ExportBudgetsQuery(string Format, List<string>? Columns = null, int? FiscalYear = null) : IRequest<byte[]>;

public class BudgetVarianceReportDto
{
    public Guid BudgetId { get; set; }
    public string BudgetName { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public decimal TotalBudget { get; set; }
    public decimal TotalActual { get; set; }
    public decimal TotalVariance { get; set; }
    public decimal VariancePercentage => TotalBudget > 0 ? (TotalVariance / TotalBudget) * 100 : 0;
    public List<BudgetVarianceLineDto> Lines { get; set; } = new();
}

public class BudgetVarianceLineDto
{
    public Guid AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public decimal Variance => ActualAmount - BudgetAmount;
    public decimal VariancePercentage => BudgetAmount > 0 ? ((ActualAmount - BudgetAmount) / BudgetAmount) * 100 : 0;
}

public class BudgetUtilizationDto
{
    public Guid BudgetId { get; set; }
    public string BudgetName { get; set; } = string.Empty;
    public decimal TotalBudget { get; set; }
    public decimal UsedAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public decimal UtilizationPercentage { get; set; }
    public List<BudgetUtilizationByCategoryDto> ByCategory { get; set; } = new();
}

public class BudgetUtilizationByCategoryDto
{
    public string Category { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal UsedAmount { get; set; }
    public decimal UtilizationPercentage { get; set; }
}
