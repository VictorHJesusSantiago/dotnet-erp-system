using MediatR;

namespace ERP.Application.Features.CRM.Activities.Queries;

public record GetActivitiesQuery(
    string? Type = null,
    string? Status = null,
    Guid? AssignedToId = null,
    Guid? RelatedToLeadId = null,
    Guid? RelatedToOpportunityId = null,
    Guid? RelatedToCustomerId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<ActivityListDto>>;

public record GetActivityByIdQuery(Guid Id) : IRequest<ActivityDetailDto>;

public record GetMyActivitiesQuery(
    string? Status = null,
    DateTime? DueDateFrom = null,
    DateTime? DueDateTo = null
) : IRequest<IReadOnlyList<ActivityListDto>>;

public record GetOverdueActivitiesQuery() : IRequest<IReadOnlyList<ActivityListDto>>;

public record GetActivityCalendarQuery(
    DateTime StartDate,
    DateTime EndDate,
    Guid? AssignedToId = null
) : IRequest<IReadOnlyList<CalendarEventDto>>;

public class ActivityListDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime ActivityDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string? RelatedTo { get; set; }
    public string? RelatedToType { get; set; }
}

public class ActivityDetailDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ActivityDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Outcome { get; set; }
    public Guid? AssignedToId { get; set; }
    public string? AssignedTo { get; set; }
    public Guid? RelatedToLeadId { get; set; }
    public string? RelatedToLeadName { get; set; }
    public Guid? RelatedToOpportunityId { get; set; }
    public string? RelatedToOpportunityName { get; set; }
    public Guid? RelatedToCustomerId { get; set; }
    public string? RelatedToCustomerName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CalendarEventDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string? Color { get; set; }
}
