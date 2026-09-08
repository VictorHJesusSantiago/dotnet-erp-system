namespace ERP.Application.DTOs.Integration;

public class SyncLogDto
{
    public Guid Id { get; set; }
    public string ExternalSystemName { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsSucceeded { get; set; }
    public int RecordsFailed { get; set; }
}
