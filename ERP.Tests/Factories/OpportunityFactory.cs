using ERP.Domain.Entities.CRM;

namespace ERP.Tests.Factories;

public static class OpportunityFactory
{
    public static Opportunity CreateOpportunity(string name = "Test Opportunity", decimal amount = 50000)
    {
        return new Opportunity
        {
            Id = Guid.NewGuid(),
            Name = name,
            Amount = amount,
            ExpectedCloseDate = DateTime.UtcNow.AddMonths(3),
            Status = OpportunityStatus.Open,
            Stage = OpportunityStage.Prospecting
        };
    }
}
