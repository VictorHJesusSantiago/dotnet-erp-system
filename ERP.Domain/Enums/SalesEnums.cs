namespace ERP.Domain.Enums;

public enum OrderStatus
{
    Draft,
    PendingApproval,
    Approved,
    Processing,
    Shipped,
    Delivered,
    Completed,
    Cancelled,
    OnHold,
    Returned
}

public enum OrderPriority
{
    Low,
    Medium,
    High,
    Urgent
}

public enum PaymentStatus
{
    Pending,
    Partial,
    Paid,
    Overdue,
    Refunded,
    Cancelled
}

public enum QuotationStatus
{
    Draft,
    Sent,
    Viewed,
    Accepted,
    Rejected,
    Expired,
    Converted
}

public enum LeadStatus
{
    New,
    Contacted,
    Qualified,
    Unqualified,
    Converted,
    Lost,
    Nurturing
}

public enum LeadSource
{
    Website,
    Referral,
    ColdCall,
    SocialMedia,
    Advertisement,
    TradeShow,
    Partner,
    Internal,
    Other
}

public enum OpportunityStage
{
    Prospecting,
    Qualification,
    NeedsAnalysis,
    Proposal,
    Negotiation,
    ClosedWon,
    ClosedLost
}

public enum CampaignType
{
    Email,
    Social,
    Webinar,
    Print,
    TV,
    Radio,
    Event,
    DirectMail,
    Other
}
