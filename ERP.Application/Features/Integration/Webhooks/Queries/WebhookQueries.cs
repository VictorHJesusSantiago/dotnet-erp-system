using MediatR;

namespace ERP.Application.Features.Integration.Webhooks.Queries;

public record GetWebhooksQuery(
    string? SearchTerm = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<WebhookListDto>>;

public record GetWebhookByIdQuery(Guid Id) : IRequest<WebhookDetailDto>;

public record GetWebhookLogsQuery(
    Guid? WebhookId = null,
    string? EventName = null,
    string? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<WebhookLogDto>>;

public record GetWebhookLogByIdQuery(Guid Id) : IRequest<WebhookLogDetailDto>;

public record GetWebhookEventsQuery() : IRequest<IReadOnlyList<WebhookEventDto>>;

public class WebhookListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool HasSecret { get; set; }
    public List<string> Events { get; set; } = new();
    public bool IsActive { get; set; }
    public int TotalTriggers { get; set; }
    public int SuccessfulTriggers { get; set; }
    public int FailedTriggers { get; set; }
    public decimal SuccessRate => TotalTriggers > 0 ? (decimal)SuccessfulTriggers / TotalTriggers * 100 : 0;
    public DateTime? LastTriggeredAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class WebhookDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool HasSecret { get; set; }
    public List<string> Events { get; set; } = new();
    public bool IsActive { get; set; }
    public List<WebhookLogDto> RecentLogs { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class WebhookLogDto
{
    public Guid Id { get; set; }
    public Guid WebhookId { get; set; }
    public string WebhookName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public DateTime TriggeredAt { get; set; }
    public TimeSpan? ResponseTime { get; set; }
}

public class WebhookLogDetailDto
{
    public Guid Id { get; set; }
    public Guid WebhookId { get; set; }
    public string WebhookName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? RequestPayload { get; set; }
    public string? ResponsePayload { get; set; }
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public DateTime TriggeredAt { get; set; }
    public TimeSpan? ResponseTime { get; set; }
}

public class WebhookEventDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}
