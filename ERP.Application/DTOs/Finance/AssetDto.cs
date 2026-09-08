namespace ERP.Application.DTOs.Finance;

public class AssetDto
{
    public Guid Id { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal CurrentValue { get; set; }
    public string Status { get; set; } = string.Empty;
}
