using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class APIConnectorLog : BaseEntity
{
    public Guid APIConnectorId { get; set; }
    public APIConnector APIConnector { get; set; } = null!;
    public string RequestUrl { get; set; } = string.Empty;
    public string RequestMethod { get; set; } = string.Empty;
    public string? RequestBody { get; set; }
    public string? RequestHeaders { get; set; }
    public int? ResponseStatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime? ResponseDate { get; set; }
    public int DurationMs { get; set; }
}
