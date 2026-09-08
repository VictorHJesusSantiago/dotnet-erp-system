namespace ERP.Application.DTOs.Manufacturing;

public class BOMDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = string.Empty;
    public int Version { get; set; }
}
