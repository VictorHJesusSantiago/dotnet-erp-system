namespace ERP.Domain.Enums;

public enum ContactType
{
    Customer,
    Supplier,
    Partner,
    Employee,
    Other
}

public enum ActivityType
{
    Call,
    Email,
    Meeting,
    Task,
    Note,
    SMS,
    WhatsApp,
    LinkedIn,
    Other
}

public enum ActivityStatus
{
    Planned,
    InProgress,
    Completed,
    Cancelled,
    Deferred
}

public enum CommunicationType
{
    Inbound,
    Outbound
}

public enum CommunicationChannel
{
    Email,
    Phone,
    SMS,
    WhatsApp,
    LinkedIn,
    SocialMedia,
    InPerson,
    Other
}

public enum CampaignStatus
{
    Draft,
    Active,
    Paused,
    Completed,
    Cancelled
}

public enum PipelineStatus
{
    Active,
    Inactive
}
