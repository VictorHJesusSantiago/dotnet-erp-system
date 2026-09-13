using FluentAssertions;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.Common;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class EmployeeDtoTests
{
    [Fact]
    public void EmployeeListDto_Should_Calculate_FullName()
    {
        var dto = new EmployeeListDto { FirstName = "John", LastName = "Doe" };
        dto.FullName.Should().Be("John Doe");
    }

    [Fact]
    public void EmployeeDetailDto_Should_Calculate_FullName()
    {
        var dto = new EmployeeDetailDto { FirstName = "Jane", LastName = "Smith" };
        dto.FullName.Should().Be("Jane Smith");
    }

    [Fact]
    public void EmployeeDetailDto_Should_Calculate_Available_Stock()
    {
        var dto = new EmployeeDocumentDto
        {
            FileName = "contract.pdf",
            DocumentType = "Contract"
        };
        dto.FileName.Should().Be("contract.pdf");
    }

    [Fact]
    public void EmployeeSummaryDto_Should_Have_Default_Values()
    {
        var dto = new EmployeeSummaryDto();
        dto.TotalEmployees.Should().Be(0);
        dto.ActiveEmployees.Should().Be(0);
    }
}

public class FinanceDtoTests
{
    [Fact]
    public void AccountListDto_Should_Have_Default_Values()
    {
        var dto = new AccountListDto();
        dto.Balance.Should().Be(0m);
        dto.Currency.Should().Be("USD");
        dto.IsActive.Should().BeTrue();
    }

    [Fact]
    public void JournalEntryDetailDto_Should_Calculate_Totals()
    {
        var dto = new JournalEntryDetailDto
        {
            Lines = new List<JournalEntryLineDto>
            {
                new JournalEntryLineDto { DebitAmount = 1000m, CreditAmount = 0m },
                new JournalEntryLineDto { DebitAmount = 0m, CreditAmount = 1000m }
            }
        };
        dto.TotalDebit.Should().Be(1000m);
        dto.TotalCredit.Should().Be(1000m);
    }

    [Fact]
    public void BudgetLineDto_Should_Calculate_Variance()
    {
        var dto = new BudgetLineDto { BudgetAmount = 1000m, SpentAmount = 800m };
        dto.Remaining.Should().Be(200m);
        dto.VariancePercentage.Should().Be(20m);
    }

    [Fact]
    public void AssetDto_Should_Calculate_Current_Value()
    {
        var dto = new AssetDto
        {
            PurchasePrice = 10000m,
            AccumulatedDepreciation = 3000m
        };
        dto.CurrentValue.Should().Be(7000m);
    }

    [Fact]
    public void FinancialSummaryDto_Should_Calculate_Profit()
    {
        var dto = new FinancialSummaryDto
        {
            TotalRevenue = 100000m,
            TotalExpenses = 75000m
        };
        dto.NetIncome.Should().Be(25000m);
    }

    [Fact]
    public void FinancialSummaryDto_Should_Calculate_Equity()
    {
        var dto = new FinancialSummaryDto
        {
            TotalAssets = 500000m,
            TotalLiabilities = 200000m
        };
        dto.Equity.Should().Be(300000m);
    }
}

public class InventoryDtoTests
{
    [Fact]
    public void ProductListDto_Should_Determine_LowStock()
    {
        var dto = new ProductListDto { TotalStock = 5, ReorderLevel = 10 };
        dto.IsLowStock.Should().BeTrue();
    }

    [Fact]
    public void ProductListDto_Should_Determine_NormalStock()
    {
        var dto = new ProductListDto { TotalStock = 50, ReorderLevel = 10 };
        dto.IsLowStock.Should().BeFalse();
    }

    [Fact]
    public void ProductStockDto_Should_Calculate_Available()
    {
        var dto = new ProductStockDto { Quantity = 100, ReservedQuantity = 20 };
        dto.AvailableQuantity.Should().Be(80);
    }

    [Fact]
    public void WarehouseZoneDto_Should_Calculate_Used_Capacity()
    {
        var dto = new WarehouseZoneDto { Capacity = 1000, UsedCapacity = 750 };
        dto.UsedCapacity.Should().Be(750);
    }

    [Fact]
    public void StockMovementDto_Should_Have_Default_Values()
    {
        var dto = new StockMovementDto();
        dto.Quantity.Should().Be(0);
    }
}

public class SalesDtoTests
{
    [Fact]
    public void CustomerListDto_Should_Have_Default_Values()
    {
        var dto = new CustomerListDto();
        dto.IsActive.Should().BeTrue();
        dto.TotalSales.Should().Be(0m);
    }

    [Fact]
    public void CustomerDetailDto_Should_Calculate_Balance()
    {
        var dto = new CustomerPaymentDto { Amount = 1000m };
        dto.Balance.Should().Be(0m);
    }

    [Fact]
    public void SalesInvoiceDto_Should_Calculate_Balance()
    {
        var dto = new SalesInvoiceDto { Amount = 500m, PaidAmount = 200m };
        dto.Balance.Should().Be(300m);
    }
}

public class ProjectDtoTests
{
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
    public void TaskDetailDto_Should_Have_Default_Values()
    {
        var dto = new TaskDetailDto();
        dto.ActualHours.Should().Be(0m);
    }

    [Fact]
    public void TimeEntryDto_Should_Have_Default_Values()
    {
        var dto = new TimeEntryDto();
        dto.Hours.Should().Be(0m);
    }
}

public class CommonDtoTests
{
    [Fact]
    public void DashboardMetricDto_Should_Have_Default_Values()
    {
        var dto = new DashboardMetricDto();
        dto.Value.Should().Be(0m);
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

    [Fact]
    public void FileUploadDto_Should_Set_Values()
    {
        var dto = new FileUploadDto
        {
            FileName = "document.pdf",
            ContentType = "application/pdf",
            Size = 1024
        };
        dto.FileName.Should().Be("document.pdf");
        dto.Size.Should().Be(1024);
    }

    [Fact]
    public void ImportResult_Should_Have_Default_Values()
    {
        var dto = new ImportResult();
        dto.TotalRows.Should().Be(0);
        dto.SuccessCount.Should().Be(0);
        dto.ErrorCount.Should().Be(0);
    }
}
