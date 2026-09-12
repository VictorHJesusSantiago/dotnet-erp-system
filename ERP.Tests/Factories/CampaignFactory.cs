using ERP.Domain.Entities.CRM;

namespace ERP.Tests.Factories;

public static class CampaignFactory
{
    public static Campaign CreateCampaign(string name = "Test Campaign")
    {
        return new Campaign
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"Test {name}",
            Type = CampaignType.Email,
            Status = CampaignStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(3),
            Budget = 10000
        };
    }
}
