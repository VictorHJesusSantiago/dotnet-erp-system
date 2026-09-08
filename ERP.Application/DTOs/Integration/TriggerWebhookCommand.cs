using MediatR;

namespace ERP.Application.DTOs.Integration;

public class TriggerWebhookCommand : IRequest<Unit>
{
    public Guid WebhookId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
}
