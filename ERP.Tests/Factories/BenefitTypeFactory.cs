using ERP.Domain.Entities.HR;

namespace ERP.Tests.Factories;

public static class BenefitTypeFactory
{
    public static BenefitType CreateBenefitType(string name = "Health Insurance")
    {
        return new BenefitType
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"Test {name}",
            Category = BenefitCategory.Health,
            IsActive = true
        };
    }
}
