using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class StockManagementTests
{
    [Fact]
    public void StockMovementDto_Should_Support_Movement_Types()
    {
        var types = new[] { "Purchase", "Sale", "Transfer", "Adjustment", "Return", "WriteOff" };
        foreach (var type in types)
        {
            var dto = new StockMovementDto { MovementType = type };
            dto.MovementType.Should().Be(type);
        }
    }

    [Fact]
    public void StockMovementDto_Should_Have_Correct_Fields()
    {
        var movement = new StockMovementDto
        {
            Id = Guid.NewGuid(),
            MovementNumber = "SM001",
            MovementType = "Purchase",
            ProductId = Guid.NewGuid(),
            FromWarehouseId = Guid.NewGuid(),
            ToWarehouseId = Guid.NewGuid(),
            Quantity = 100,
            UnitCost = 15.00m,
            TotalCost = 1500m,
            Status = "Completed",
            ReferenceNumber = "PO-001",
            Notes = "Purchase order"
        };
        movement.Quantity.Should().Be(100);
        movement.TotalCost.Should().Be(1500m);
    }

    [Fact]
    public void StockMovementDto_Should_Handle_Negative_Quantity()
    {
        var dto = new StockMovementDto { Quantity = -50, MovementType = "Sale" };
        dto.Quantity.Should().BeNegative();
    }
}

public class WarehouseTests
{
    [Fact]
    public void WarehouseDto_Should_Have_Correct_Fields()
    {
        var warehouse = new WarehouseDto
        {
            Id = Guid.NewGuid(),
            Code = "WH001",
            Name = "Main Warehouse",
            Address = "123 Warehouse St",
            ContactPerson = "John Doe",
            Phone = "+1-555-123-4567",
            Email = "warehouse@test.com",
            TotalCapacity = 10000,
            UsedCapacity = 7500,
            IsDefault = true,
            IsActive = true
        };
        warehouse.Name.Should().Be("Main Warehouse");
        warehouse.IsDefault.Should().BeTrue();
    }

    [Fact]
    public void WarehouseZoneDto_Should_Have_Correct_Fields()
    {
        var zone = new WarehouseZoneDto
        {
            Id = Guid.NewGuid(),
            Code = "ZN001",
            Name = "Storage A",
            Capacity = 5000,
            UsedCapacity = 3000,
            IsActive = true
        };
        zone.Name.Should().Be("Storage A");
    }

    [Fact]
    public void Warehouse_Should_Calculate_Utilization()
    {
        var warehouse = new WarehouseDto
        {
            TotalCapacity = 10000,
            UsedCapacity = 7500
        };
        var utilization = (decimal)warehouse.UsedCapacity / warehouse.TotalCapacity * 100;
        utilization.Should().Be(75m);
    }
}

public class BatchTests
{
    [Fact]
    public void BatchDto_Should_Have_Correct_Fields()
    {
        var batch = new BatchDto
        {
            Id = Guid.NewGuid(),
            BatchNumber = "BATCH001",
            ProductId = Guid.NewGuid(),
            WarehouseId = Guid.NewGuid(),
            Quantity = 500,
            ManufactureDate = DateTime.UtcNow.AddMonths(-6),
            ExpiryDate = DateTime.UtcNow.AddMonths(18),
            Status = "Active"
        };
        batch.BatchNumber.Should().Be("BATCH001");
        batch.Quantity.Should().Be(500);
    }

    [Fact]
    public void BatchDto_Should_Handle_Expired_Batch()
    {
        var batch = new BatchDto
        {
            ExpiryDate = DateTime.UtcNow.AddDays(-1),
            Status = "Expired"
        };
        batch.Status.Should().Be("Expired");
    }
}

public class ProductCategoryTests
{
    [Fact]
    public void ProductCategoryDto_Should_Have_Correct_Fields()
    {
        var category = new ProductCategoryDto
        {
            Id = Guid.NewGuid(),
            Code = "ELEC",
            Name = "Electronics",
            Description = "Electronic products",
            ParentId = null,
            SortOrder = 1,
            IsActive = true,
            ProductCount = 150
        };
        category.Name.Should().Be("Electronics");
        category.ProductCount.Should().Be(150);
    }

    [Fact]
    public void ProductCategoryDto_Should_Support_Nesting()
    {
        var parent = new ProductCategoryDto { Id = Guid.NewGuid(), Name = "Electronics" };
        var child = new ProductCategoryDto { Id = Guid.NewGuid(), Name = "Phones", ParentId = parent.Id };
        child.ParentId.Should().Be(parent.Id);
    }
}

public class ProductVariantTests
{
    [Fact]
    public void ProductVariantDto_Should_Have_Correct_Fields()
    {
        var variant = new ProductVariantDto
        {
            Id = Guid.NewGuid(),
            VariantCode = "V001",
            ProductId = Guid.NewGuid(),
            Name = "Red - Large",
            SKU = "SKU001-RL",
            UnitPrice = 35.00m,
            CostPrice = 18.00m,
            Stock = 100,
            IsActive = true,
            Attributes = new Dictionary<string, string> { { "Color", "Red" }, { "Size", "Large" } }
        };
        variant.Name.Should().Be("Red - Large");
        variant.Attributes.Should().ContainKey("Color");
    }
}

public class InventorySummaryTests
{
    [Fact]
    public void InventorySummaryDto_Should_Have_Correct_Fields()
    {
        var summary = new InventorySummaryDto
        {
            TotalProducts = 1500,
            TotalStockValue = 250000m,
            LowStockProducts = 25,
            OutOfStockProducts = 5,
            TotalWarehouses = 3,
            TotalMovementsToday = 45
        };
        summary.TotalProducts.Should().Be(1500);
        summary.LowStockProducts.Should().Be(25);
    }
}
