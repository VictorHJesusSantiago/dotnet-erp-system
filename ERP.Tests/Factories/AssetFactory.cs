using ERP.Domain.Entities.Finance;

namespace ERP.Tests.Factories;

public static class AssetFactory
{
    public static Asset CreateAsset(string code = "AST001", string name = "Test Asset")
    {
        return new Asset
        {
            Id = Guid.NewGuid(),
            AssetCode = code,
            Name = name,
            Description = $"Test {name}",
            Category = AssetCategory.Computer,
            PurchaseDate = DateTime.UtcNow.AddYears(-1),
            PurchasePrice = 5000,
            CurrentValue = 3500,
            SalvageValue = 500,
            UsefulLifeMonths = 36,
            DepreciationMethod = DepreciationMethod.StraightLine,
            Status = AssetStatus.Active
        };
    }
}
