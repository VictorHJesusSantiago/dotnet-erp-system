using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class SerialNumberHistory : BaseEntity
{
    public Guid SerialNumberId { get; set; }
    public SerialNumber SerialNumber { get; set; } = null!;
    public string Action { get; set; } = string.Empty;
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public DateTime ActionDate { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ReferenceNumber { get; set; }
}
