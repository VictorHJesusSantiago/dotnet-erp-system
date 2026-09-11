namespace ERP.Domain.Enums;

public enum WorkOrderStatus
{
    Draft,
    Planned,
    Released,
    InProgress,
    OnHold,
    Completed,
    Cancelled,
    Closed
}

public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum OperationStatus
{
    Pending,
    InProgress,
    Completed,
    OnHold,
    Cancelled
}

public enum QCIssueStatus
{
    Open,
    InProgress,
    Resolved,
    Closed,
    Reopened
}

public enum QCIssueSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum BOMStatus
{
    Draft,
    Active,
    Inactive,
    Obsolete
}

public enum ProductionLineStatus
{
    Active,
    Inactive,
    UnderMaintenance,
    Decommissioned
}
