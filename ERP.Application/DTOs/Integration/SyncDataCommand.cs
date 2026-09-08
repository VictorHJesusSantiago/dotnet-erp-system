using MediatR;

namespace ERP.Application.DTOs.Integration;

public class SyncDataCommand : IRequest<SyncResult>
{
    public Guid ExternalSystemId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string? Data { get; set; }
}

public class SyncResult
{
    public bool Success { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsSucceeded { get; set; }
    public int RecordsFailed { get; set; }
    public string? ErrorMessage { get; set; }
}
