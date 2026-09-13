using FluentAssertions;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.Common;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class DtoTests
{
    [Fact]
    public void EmployeeListDto_Should_Calculate_FullName()
    {
        var dto = new EmployeeListDto { FirstName = "John", LastName = "Doe" };
        dto.FullName.Should().Be("John Doe");
    }

    [Fact]
    public void AccountDetailDto_Should_Calculate_Balance()
    {
        var dto = new AccountDetailDto { DebitTotal = 1000m, CreditTotal = 500m };
        dto.Balance.Should().Be(500m);
    }

    [Fact]
    public void BudgetDto_Should_Calculate_Remaining()
    {
        var dto = new BudgetDto { TotalBudget = 10000m, SpentAmount = 3000m };
        dto.Remaining.Should().Be(7000m);
    }

    [Fact]
    public void BudgetDto_Should_Calculate_Utilization()
    {
        var dto = new BudgetDto { TotalBudget = 10000m, SpentAmount = 2500m };
        dto.UtilizationPercentage.Should().Be(25m);
    }

    [Fact]
    public void ProductStockDto_Should_Calculate_Available()
    {
        var dto = new ProductStockDto { Quantity = 100, ReservedQuantity = 20 };
        dto.AvailableQuantity.Should().Be(80);
    }

    [Fact]
    public void StockDto_Should_Calculate_Available()
    {
        var dto = new StockDto { Quantity = 50, ReservedQuantity = 10 };
        dto.AvailableQuantity.Should().Be(40);
    }

    [Fact]
    public void CustomerPaymentDto_Should_Calculate_Balance()
    {
        var dto = new CustomerPaymentDto { Amount = 1000m };
        dto.Balance.Should().Be(0m);
    }

    [Fact]
    public void ProjectListDto_Should_Calculate_BudgetUtilization()
    {
        var dto = new ProjectListDto { Budget = 10000m, SpentAmount = 2500m };
        dto.BudgetUtilization.Should().Be(25m);
    }

    [Fact]
    public void ProjectListDto_Should_Calculate_ProgressPercentage()
    {
        var dto = new ProjectListDto { TotalTasks = 10, CompletedTasks = 5 };
        dto.ProgressPercentage.Should().Be(50m);
    }

    [Fact]
    public void DashboardMetricDto_Should_Have_Default_Values()
    {
        var dto = new DashboardMetricDto();
        dto.Value.Should().Be(0m);
    }

    [Fact]
    public void DateRangeDto_Should_Set_Dates()
    {
        var start = DateTime.UtcNow;
        var end = start.AddDays(30);
        var dto = new DateRangeDto { StartDate = start, EndDate = end };
        dto.StartDate.Should().Be(start);
        dto.EndDate.Should().Be(end);
    }

    [Fact]
    public void NotificationDto_Should_Have_Default_Values()
    {
        var dto = new NotificationDto();
        dto.IsRead.Should().BeFalse();
    }

    [Fact]
    public void ChartDataDto_Should_Set_Values()
    {
        var dto = new ChartDataDto { Label = "Jan", Value = 1000m, Color = "#FF0000" };
        dto.Label.Should().Be("Jan");
        dto.Value.Should().Be(1000m);
        dto.Color.Should().Be("#FF0000");
    }

    [Fact]
    public void AuditLogDto_Should_Set_Values()
    {
        var dto = new AuditLogDto
        {
            Action = "Create",
            EntityName = "Employee",
            EntityId = Guid.NewGuid()
        };
        dto.Action.Should().Be("Create");
        dto.EntityName.Should().Be("Employee");
    }
}
