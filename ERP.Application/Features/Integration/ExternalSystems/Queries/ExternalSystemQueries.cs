using MediatR;

namespace ERP.Application.Features.Integration.ExternalSystems.Queries;

public record GetExternalSystemsQuery(
    string? SearchTerm = null,
    string? SystemType = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<ExternalSystemListDto>>;

public record GetExternalSystemByIdQuery(Guid Id) : IRequest<ExternalSystemDetailDto>;

public record GetSyncLogsQuery(
    Guid? SystemId = null,
    string? EntityType = null,
    string? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<SyncLogDto>>;

public record GetSyncLogByIdQuery(Guid Id) : IRequest<SyncLogDetailDto>;

public record GetSystemTypesQuery() : IRequest<IReadOnlyList<SystemTypeDto>>;

public record ExportExternalSystemsQuery(string Format, List<string>? Columns = null) : IRequest<byte[]>;

public class ExternalSystemListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SystemType { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? LastSyncStatus { get; set; }
    public DateTime? LastSyncDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExternalSystemDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SystemType { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public bool HasApiKey { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<SyncLogDto> RecentSyncs { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class SyncLogDto
{
    public Guid Id { get; set; }
    public Guid SystemId { get; set; }
    public string SystemName { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Message { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsCreated { get; set; }
    public int RecordsUpdated { get; set; }
    public int RecordsFailed { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public TimeSpan? Duration => CompletedAt.HasValue ? CompletedAt.Value - StartedAt : null;
}

public class SyncLogDetailDto
{
    public Guid Id { get; set; }
    public Guid SystemId { get; set; }
    public string SystemName { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Message { get; set; }
    public string? ErrorMessage { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsCreated { get; set; }
    public int RecordsUpdated { get; set; }
    public int RecordsFailed { get; set; }
    public string? RequestPayload { get; set; }
    public string? ResponsePayload { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class SystemTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsBuiltIn { get; set; }
}
