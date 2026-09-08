namespace ERP.Application.DTOs.CRM;

public class CampaignDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public decimal ActualCost { get; set; }
    public int ExpectedLeads { get; set; }
    public int ActualLeads { get; set; }
    public string Status { get; set; } = string.Empty;
}
