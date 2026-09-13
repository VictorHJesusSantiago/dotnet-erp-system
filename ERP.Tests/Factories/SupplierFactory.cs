using ERP.Domain.Entities.SupplyChain;

namespace ERP.Tests.Factories;

public static class SupplierFactory
{
    public static Supplier CreateSupplier(string code = "SUP001", string name = "Test Supplier")
    {
        return new Supplier
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Email = "supplier@test.com",
            Phone = "1234567890",
            Status = SupplierStatus.Active
        };
    }
}
