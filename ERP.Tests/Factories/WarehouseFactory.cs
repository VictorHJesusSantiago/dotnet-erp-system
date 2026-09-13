using ERP.Domain.Entities.Inventory;

namespace ERP.Tests.Factories;

public static class WarehouseFactory
{
    public static Warehouse CreateWarehouse(string code = "WH001", string name = "Main Warehouse")
    {
        return new Warehouse
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = $"Test {name}",
            Status = WarehouseStatus.Active,
            IsDefault = true
        };
    }
}
