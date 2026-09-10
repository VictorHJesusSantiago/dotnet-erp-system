using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class FinancialReport : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public ReportType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Currency { get; set; } = "USD";
    public string? GeneratedBy { get; set; }
    public DateTime? GeneratedAt { get; set; }
    public ReportStatus Status { get; set; }
    public string? ReportData { get; set; }
    public string? Notes { get; set; }
    public bool IsComparative { get; set; }
    public DateTime? ComparisonStartDate { get; set; }
    public DateTime? ComparisonEndDate { get; set; }
}

public enum ReportType
{
    BalanceSheet,
    IncomeStatement,
    CashFlowStatement,
    TrialBalance,
    GeneralLedger,
    AccountsReceivable,
    AccountsPayable,
    BudgetVsActual,
    TaxReport
}

public enum ReportStatus
{
    Draft,
    Generated,
    Reviewed,
    Published,
    Archived
}
