using MediatR;

namespace ERP.Application.Features.Integration.ExternalSystems.Commands;

public record CreateExternalSystemCommand(
    string Name,
    string SystemType,
    string ApiUrl,
    string? ApiKey,
    string? Description,
    bool IsActive
) : IRequest<Guid>;

public record UpdateExternalSystemCommand(
    Guid Id,
    string Name,
    string SystemType,
    string ApiUrl,
    string? ApiKey,
    string? Description,
    bool IsActive
) : IRequest<Unit>;

public record DeleteExternalSystemCommand(Guid Id) : IRequest<Unit>;

public record TestConnectionCommand(Guid Id) : IRequest<bool>;

public record SyncDataCommand(
    Guid SystemId,
    string EntityType,
    string? Direction,
    DateTime? LastSyncDate
) : IRequest<SyncResultDto>;

public record CreateSyncLogCommand(
    Guid SystemId,
    string EntityType,
    string Status,
    string? Message,
    int RecordsProcessed,
    int RecordsFailed
) : IRequest<Guid>;

public class SyncResultDto
{
    public Guid SyncLogId { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RecordsProcessed { get; set; }
    public int RecordsCreated { get; set; }
    public int RecordsUpdated { get; set; }
    public int RecordsFailed { get; set; }
    public List<string> Errors { get; set; } = new();
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
