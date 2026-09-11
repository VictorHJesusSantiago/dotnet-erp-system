namespace ERP.Domain.Enums;

public enum ProjectStatus
{
    Planning,
    Active,
    OnHold,
    Completed,
    Cancelled,
    Archived
}

public enum TaskStatus
{
    NotStarted,
    InProgress,
    OnHold,
    Completed,
    Cancelled,
    Deferred
}

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum DependencyType
{
    FinishToStart,
    StartToStart,
    FinishToFinish,
    StartToFinish
}

public enum ProjectResourceType
{
    Internal,
    External,
    Contractor,
    Consultant
}

public enum TimeEntryStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected,
    Billable,
    NonBillable
}

public enum ExpenseStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected,
    Reimbursed
}

public enum ReportType
{
    Status,
    Progress,
    Financial,
    Resource,
    Risk,
    Custom
}
