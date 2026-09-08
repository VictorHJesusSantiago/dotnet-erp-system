namespace ERP.Application.DTOs.Integration;

public class WebhookDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastTriggeredDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
