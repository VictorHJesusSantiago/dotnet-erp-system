using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class HREntityFactoryTests
{
    [Fact]
    public void CreateEmployee_Should_Be_Valid()
    {
        var employee = new EmployeeDetailDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            HireDate = DateTime.UtcNow.AddYears(-2),
            EmploymentStatus = "Active",
            EmploymentType = "FullTime"
        };
        employee.FullName.Should().Be("John Doe");
        employee.EmploymentStatus.Should().Be("Active");
    }

    [Fact]
    public void CreateDepartment_Should_Be_Valid()
    {
        var dept = new DepartmentListDto
        {
            Id = Guid.NewGuid(),
            Code = "ENG",
            Name = "Engineering",
            EmployeeCount = 25,
            IsActive = true
        };
        dept.Name.Should().Be("Engineering");
        dept.EmployeeCount.Should().Be(25);
    }

    [Fact]
    public void CreatePosition_Should_Be_Valid()
    {
        var pos = new PositionDto
        {
            Id = Guid.NewGuid(),
            Code = "SE",
            Name = "Software Engineer",
            Level = "Senior",
            MinSalary = 80000m,
            MaxSalary = 120000m,
            CurrentHeadcount = 10
        };
        pos.Level.Should().Be("Senior");
        pos.MaxSalary.Should().Be(120000m);
    }

    [Fact]
    public void CreateAttendance_Should_Be_Valid()
    {
        var att = new AttendanceDto
        {
            Id = Guid.NewGuid(),
            EmployeeId = Guid.NewGuid(),
            Date = DateTime.UtcNow,
            CheckInTime = new TimeSpan(9, 0, 0),
            CheckOutTime = new TimeSpan(17, 0, 0),
            TotalHours = new TimeSpan(8, 0, 0),
            Status = "Present"
        };
        att.Status.Should().Be("Present");
    }

    [Fact]
    public void CreateLeave_Should_Be_Valid()
    {
        var leave = new LeaveDto
        {
            Id = Guid.NewGuid(),
            EmployeeId = Guid.NewGuid(),
            LeaveType = "Annual",
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(5),
            TotalDays = 5,
            Status = "Pending"
        };
        leave.TotalDays.Should().Be(5);
    }

    [Fact]
    public void CreatePayroll_Should_Be_Valid()
    {
        var payroll = new PayrollDto
        {
            Id = Guid.NewGuid(),
            EmployeeId = Guid.NewGuid(),
            BasicSalary = 5000m,
            Allowances = 500m,
            TaxDeduction = 750m,
            Status = "Draft"
        };
        payroll.BasicSalary.Should().Be(5000m);
    }
}

public class FinanceEntityFactoryTests
{
    [Fact]
    public void CreateJournalEntry_Should_Be_Balanced()
    {
        var lines = new List<JournalEntryLineDto>
        {
            new JournalEntryLineDto { AccountCode = "1001", AccountName = "Cash", DebitAmount = 1000m, CreditAmount = 0m },
            new JournalEntryLineDto { AccountCode = "4001", AccountName = "Revenue", DebitAmount = 0m, CreditAmount = 1000m }
        };
        var totalDebit = lines.Sum(l => l.DebitAmount);
        var totalCredit = lines.Sum(l => l.CreditAmount);
        totalDebit.Should().Be(totalCredit);
    }

    [Fact]
    public void CreateBudget_Should_Be_Valid()
    {
        var budget = new BudgetDto
        {
            Id = Guid.NewGuid(),
            Name = "2024 Marketing Budget",
            FiscalYear = 2024,
            TotalBudget = 100000m,
            Status = "Active",
            Lines = new List<BudgetLineDto>
            {
                new BudgetLineDto { AccountCode = "6001", AccountName = "Advertising", BudgetAmount = 50000m },
                new BudgetLineDto { AccountCode = "6002", AccountName = "Events", BudgetAmount = 30000m }
            }
        };
        budget.TotalBudget.Should().Be(100000m);
        budget.Lines.Should().HaveCount(2);
    }

    [Fact]
    public void CreateAsset_Should_Be_Valid()
    {
        var asset = new AssetDto
        {
            Id = Guid.NewGuid(),
            AssetCode = "AST001",
            Name = "Office Computer",
            PurchasePrice = 1500m,
            DepreciationRate = 20m,
            UsefulLifeMonths = 60,
            Status = "Active"
        };
        asset.PurchasePrice.Should().Be(1500m);
        asset.Status.Should().Be("Active");
    }
}

public class InventoryEntityFactoryTests
{
    [Fact]
    public void CreateProduct_Should_Be_Valid()
    {
        var product = new ProductDetailDto
        {
            Id = Guid.NewGuid(),
            SKU = "SKU001",
            Name = "Premium Widget",
            UnitPrice = 49.99m,
            CostPrice = 25.00m,
            TotalStock = 500,
            ReorderLevel = 50,
            IsActive = true
        };
        product.SKU.Should().Be("SKU001");
        product.AvailableStock.Should().Be(500);
    }

    [Fact]
    public void CreateWarehouse_Should_Be_Valid()
    {
        var warehouse = new WarehouseDto
        {
            Id = Guid.NewGuid(),
            Code = "WH001",
            Name = "Main Warehouse",
            TotalCapacity = 10000,
            UsedCapacity = 7500,
            Zones = new List<WarehouseZoneDto>
            {
                new WarehouseZoneDto { Code = "ZN001", Name = "Storage A", Capacity = 5000 }
            }
        };
        warehouse.Zones.Should().HaveCount(1);
    }

    [Fact]
    public void CreateStockMovement_Should_Be_Valid()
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
            Status = "Completed"
        };
        movement.Quantity.Should().Be(100);
    }
}

public class SalesEntityFactoryTests
{
    [Fact]
    public void CreateCustomer_Should_Be_Valid()
    {
        var customer = new CustomerDetailDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corporation",
            Email = "orders@acme.com",
            CreditLimit = 50000m,
            PaymentTermsDays = 30,
            IsActive = true
        };
        customer.CreditLimit.Should().Be(50000m);
    }

    [Fact]
    public void CreateSalesOrder_Should_Be_Valid()
    {
        var order = new SalesOrderDetailDto
        {
            Id = Guid.NewGuid(),
            OrderNumber = "SO001",
            CustomerId = Guid.NewGuid(),
            OrderDate = DateTime.UtcNow,
            SubTotal = 1000m,
            TaxAmount = 150m,
            Status = "Draft",
            Items = new List<SalesOrderItemDetailDto>
            {
                new SalesOrderItemDetailDto { ProductName = "Widget", Quantity = 10, UnitPrice = 100m }
            }
        };
        order.Items.Should().HaveCount(1);
    }
}

public class ProjectEntityFactoryTests
{
    [Fact]
    public void CreateProject_Should_Be_Valid()
    {
        var project = new ProjectDetailDto
        {
            Id = Guid.NewGuid(),
            ProjectCode = "PRJ001",
            Name = "Mobile App Development",
            Budget = 200000m,
            Status = "Active",
            TotalTasks = 50,
            CompletedTasks = 20,
            Tasks = new List<TaskDto>(),
            Milestones = new List<MilestoneDto>()
        };
        project.ProgressPercentage.Should().Be(40m);
    }

    [Fact]
    public void CreateTask_Should_Be_Valid()
    {
        var task = new TaskDetailDto
        {
            Id = Guid.NewGuid(),
            TaskCode = "TSK001",
            Name = "Design UI Mockups",
            Priority = "High",
            Status = "InProgress",
            EstimatedHours = 40m,
            Dependencies = new List<TaskDependencyDto>(),
            Dependents = new List<TaskDependencyDto>()
        };
        task.Priority.Should().Be("High");
    }

    [Fact]
    public void CreateMilestone_Should_Be_Valid()
    {
        var milestone = new MilestoneDto
        {
            Id = Guid.NewGuid(),
            Name = "Beta Release",
            DueDate = DateTime.UtcNow.AddMonths(3),
            TotalTasks = 10,
            CompletedTasks = 7
        };
        milestone.TotalTasks.Should().Be(10);
    }
}
