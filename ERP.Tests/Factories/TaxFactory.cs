using ERP.Domain.Entities.Finance;

namespace ERP.Tests.Factories;

public static class TaxFactory
{
    public static Tax CreateTax(string code = "VAT01", string name = "VAT")
    {
        return new Tax
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = $"Test {name}",
            Type = TaxType.VAT,
            Rate = 10,
            IsActive = true
        };
    }
}
