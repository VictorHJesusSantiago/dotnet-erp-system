namespace ERP.Domain.Enums;

public enum DocumentStatus
{
    Draft,
    UnderReview,
    Approved,
    Published,
    Archived,
    Obsolete
}

public enum DocumentApprovalStatus
{
    Pending,
    Approved,
    Rejected,
    Recalled
}

public enum SyncStatus
{
    Pending,
    InProgress,
    Completed,
    Failed,
    Cancelled
}

public enum WebhookStatus
{
    Active,
    Inactive,
    Failed
}

public enum APIConnectorStatus
{
    Active,
    Inactive,
    Error,
    RateLimited
}

public enum IntegrationType
{
    ERP,
    CRM,
    Accounting,
    HR,
    Inventory,
    ECommerce,
    Shipping,
    Payment,
    Custom
}

public enum NotificationType
{
    Info,
    Warning,
    Error,
    Success
}

public enum NotificationChannel
{
    InApp,
    Email,
    SMS,
    Push,
    Slack,
    Teams
}

public enum SettingType
{
    String,
    Integer,
    Decimal,
    Boolean,
    Date,
    DateTime,
    Json,
    Encrypted
}
