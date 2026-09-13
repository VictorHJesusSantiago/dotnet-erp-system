using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class WorkOrderTests
{
    [Fact]
    public void WorkOrderDto_Should_Have_Correct_Fields()
    {
        var workOrder = new WorkOrderDto
        {
            Id = Guid.NewGuid(),
            WorkOrderNumber = "WO001",
            ProductId = Guid.NewGuid(),
            ProductName = "Widget A",
            Quantity = 100,
            PlannedStartDate = DateTime.UtcNow,
            PlannedEndDate = DateTime.UtcNow.AddDays(14),
            ActualStartDate = DateTime.UtcNow.AddDays(1),
            ActualEndDate = null,
            Status = "InProgress",
            Priority = "High",
            AssignedToName = "Production Team A",
            WarehouseId = Guid.NewGuid(),
            WarehouseName = "Main Warehouse"
        };
        workOrder.WorkOrderNumber.Should().Be("WO001");
        workOrder.Quantity.Should().Be(100);
    }

    [Fact]
    public void WorkOrderDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "Draft", "Planned", "InProgress", "OnHold", "Completed", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new WorkOrderDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }

    [Fact]
    public void WorkOrderDto_Should_Support_Various_Priorities()
    {
        var priorities = new[] { "Low", "Medium", "High", "Critical" };
        foreach (var priority in priorities)
        {
            var dto = new WorkOrderDto { Priority = priority };
            dto.Priority.Should().Be(priority);
        }
    }

    [Fact]
    public void WorkOrderDetailDto_Should_Have_All_Fields()
    {
        var workOrder = new WorkOrderDetailDto
        {
            Id = Guid.NewGuid(),
            WorkOrderNumber = "WO001",
            ProductId = Guid.NewGuid(),
            ProductName = "Widget A",
            Quantity = 100,
            CompletedQuantity = 75,
            DefectQuantity = 2,
            PlannedStartDate = DateTime.UtcNow,
            PlannedEndDate = DateTime.UtcNow.AddDays(14),
            ActualStartDate = DateTime.UtcNow.AddDays(1),
            Status = "InProgress",
            BOMId = Guid.NewGuid(),
            BOMName = "Widget A BOM",
            Operations = new List<WorkOrderOperationDto>(),
            Materials = new List<WorkOrderMaterialDto>()
        };
        workOrder.CompletedQuantity.Should().Be(75);
        workOrder.Operations.Should().BeEmpty();
    }
}

public class WorkOrderOperationTests
{
    [Fact]
    public void WorkOrderOperationDto_Should_Have_Correct_Fields()
    {
        var operation = new WorkOrderOperationDto
        {
            Id = Guid.NewGuid(),
            WorkOrderId = Guid.NewGuid(),
            OperationName = "Assembly",
            Sequence = 1,
            PlannedHours = 8m,
            ActualHours = 6.5m,
            Status = "Completed",
            AssignedToName = "Team A",
            Notes = "Assembly completed"
        };
        operation.OperationName.Should().Be("Assembly");
        operation.Sequence.Should().Be(1);
    }

    [Fact]
    public void WorkOrderOperationDto_Should_Handle_Sequence_Ordering()
    {
        var operations = new List<WorkOrderOperationDto>
        {
            new WorkOrderOperationDto { Sequence = 3, OperationName = "Packaging" },
            new WorkOrderOperationDto { Sequence = 1, OperationName = "Cutting" },
            new WorkOrderOperationDto { Sequence = 2, OperationName = "Assembly" }
        };
        var sorted = operations.OrderBy(o => o.Sequence).ToList();
        sorted[0].OperationName.Should().Be("Cutting");
        sorted[1].OperationName.Should().Be("Assembly");
        sorted[2].OperationName.Should().Be("Packaging");
    }
}

public class WorkOrderMaterialTests
{
    [Fact]
    public void WorkOrderMaterialDto_Should_Have_Correct_Fields()
    {
        var material = new WorkOrderMaterialDto
        {
            Id = Guid.NewGuid(),
            WorkOrderId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ProductName = "Steel Sheet",
            RequiredQuantity = 50,
            AllocatedQuantity = 50,
            UnitCost = 25.00m,
            TotalCost = 1250m,
            WarehouseId = Guid.NewGuid(),
            WarehouseName = "Raw Material Warehouse"
        };
        material.ProductName.Should().Be("Steel Sheet");
        material.TotalCost.Should().Be(1250m);
    }

    [Fact]
    public void WorkOrderMaterialDto_Should_Handle_Partial_Allocation()
    {
        var material = new WorkOrderMaterialDto
        {
            RequiredQuantity = 100,
            AllocatedQuantity = 75
        };
        var shortfall = material.RequiredQuantity - material.AllocatedQuantity;
        shortfall.Should().Be(25);
    }
}

public class BillOfMaterialsTests
{
    [Fact]
    public void BillOfMaterialsDto_Should_Have_Correct_Fields()
    {
        var bom = new BillOfMaterialsDto
        {
            Id = Guid.NewGuid(),
            BOMCode = "BOM001",
            Name = "Widget A BOM",
            ProductId = Guid.NewGuid(),
            ProductName = "Widget A",
            Version = "1.0",
            Status = "Active",
            TotalCost = 150.00m,
            Items = new List<BOMItemDto>()
        };
        bom.BOMCode.Should().Be("BOM001");
        bom.TotalCost.Should().Be(150.00m);
    }

    [Fact]
    public void BillOfMaterialsDto_Should_Support_Versions()
    {
        var versions = new[] { "1.0", "1.1", "2.0", "2.1" };
        foreach (var version in versions)
        {
            var dto = new BillOfMaterialsDto { Version = version };
            dto.Version.Should().Be(version);
        }
    }
}

public class BOMItemTests
{
    [Fact]
    public void BOMItemDto_Should_Have_Correct_Fields()
    {
        var item = new BOMItemDto
        {
            Id = Guid.NewGuid(),
            BOMId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ProductName = "Steel Sheet",
            Quantity = 2,
            UnitCost = 25.00m,
            TotalCost = 50.00m,
            WastePercentage = 5m,
            Notes = "Cut to size"
        };
        item.ProductName.Should().Be("Steel Sheet");
        item.WastePercentage.Should().Be(5m);
    }

    [Fact]
    public void BOMItemDto_Should_Calculate_Cost_With_Waste()
    {
        var item = new BOMItemDto
        {
            Quantity = 10,
            UnitCost = 20.00m,
            WastePercentage = 10m
        };
        var costWithWaste = item.Quantity * item.UnitCost * (1 + item.WastePercentage / 100);
        costWithWaste.Should().Be(220.00m);
    }
}

public class ProductionLineTests
{
    [Fact]
    public void ProductionLineDto_Should_Have_Correct_Fields()
    {
        var line = new ProductionLineDto
        {
            Id = Guid.NewGuid(),
            Code = "PL001",
            Name = "Assembly Line A",
            Capacity = 500,
            CurrentLoad = 350,
            Efficiency = 85m,
            Status = "Active",
            ManagerName = "John Doe"
        };
        line.Name.Should().Be("Assembly Line A");
        line.Efficiency.Should().Be(85m);
    }
}
