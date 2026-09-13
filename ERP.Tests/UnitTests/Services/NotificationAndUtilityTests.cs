using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class NotificationAndUtilityTests
{
    [Fact]
    public void SendNotificationRequest_Should_Set_Values()
    {
        var req = new SendNotificationRequest
        {
            UserId = Guid.NewGuid(),
            Title = "Test",
            Message = "Hello",
            Type = "Info",
            Channel = "InApp"
        };
        req.Title.Should().Be("Test");
        req.Type.Should().Be("Info");
    }

    [Fact]
    public void EmailMessageDto_Should_Set_Values()
    {
        var msg = new EmailMessageDto
        {
            To = "test@test.com",
            Subject = "Hello",
            Body = "Body",
            IsHtml = true
        };
        msg.IsHtml.Should().BeTrue();
    }

    [Fact]
    public void EmailAttachmentDto_Should_Set_Values()
    {
        var att = new EmailAttachmentDto
        {
            FileName = "file.pdf",
            Content = new byte[] { 1, 2, 3 },
            ContentType = "application/pdf"
        };
        att.Content.Should().HaveCount(3);
    }

    [Fact]
    public void BaseDto_Should_Set_Values()
    {
        var dto = new BaseDto
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "admin"
        };
        dto.CreatedBy.Should().Be("admin");
    }

    [Fact]
    public void LookupDto_Should_Set_Values()
    {
        var dto = new LookupDto
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Code = "T001",
            IsActive = true
        };
        dto.IsActive.Should().BeTrue();
    }

    [Fact]
    public void CreateDto_Should_Set_Values()
    {
        var dto = new CreateDto { CreatedBy = "admin" };
        dto.CreatedBy.Should().Be("admin");
    }

    [Fact]
    public void UpdateDto_Should_Set_Values()
    {
        var dto = new UpdateDto { LastModifiedBy = "admin" };
        dto.LastModifiedBy.Should().Be("admin");
    }

    [Fact]
    public void DeleteDto_Should_Set_Values()
    {
        var dto = new DeleteDto { DeletedBy = "admin", Reason = "Cleanup" };
        dto.Reason.Should().Be("Cleanup");
    }
}

public class HRBenefitAndDocumentTests
{
    [Fact]
    public void EmployeeBenefitDto_Should_Set_Values()
    {
        var dto = new EmployeeBenefitDto
        {
            Id = Guid.NewGuid(),
            BenefitType = "Health Insurance",
            Amount = 500m,
            IsActive = true
        };
        dto.Amount.Should().Be(500m);
    }

    [Fact]
    public void EmployeeDocumentDto_Should_Set_Values()
    {
        var dto = new EmployeeDocumentDto
        {
            Id = Guid.NewGuid(),
            FileName = "contract.pdf",
            DocumentType = "Contract"
        };
        dto.FileName.Should().Be("contract.pdf");
    }

    [Fact]
    public void AddressDto_Should_Set_Values()
    {
        var dto = new AddressDto
        {
            Street1 = "123 Main St",
            City = "New York",
            State = "NY",
            PostalCode = "10001",
            Country = "US"
        };
        dto.City.Should().Be("New York");
    }

    [Fact]
    public void EmergencyContactDto_Should_Set_Values()
    {
        var dto = new EmergencyContactDto
        {
            Name = "Jane Doe",
            Relationship = "Spouse",
            Phone = "5551234567"
        };
        dto.Relationship.Should().Be("Spouse");
    }
}

public class FinanceBudgetAndAssetTests
{
    [Fact]
    public void BudgetLineDto_Should_Calculate_Remaining()
    {
        var dto = new BudgetLineDto { BudgetAmount = 1000m, SpentAmount = 700m };
        dto.Remaining.Should().Be(300m);
    }

    [Fact]
    public void BudgetLineDto_Should_Calculate_Variance()
    {
        var dto = new BudgetLineDto { BudgetAmount = 1000m, SpentAmount = 1200m };
        dto.VariancePercentage.Should().Be(-20m);
    }

    [Fact]
    public void AssetDto_Should_Calculate_CurrentValue()
    {
        var dto = new AssetDto
        {
            PurchasePrice = 10000m,
            AccumulatedDepreciation = 4000m
        };
        dto.CurrentValue.Should().Be(6000m);
    }

    [Fact]
    public void CurrencyDto_Should_Set_Values()
    {
        var dto = new CurrencyDto
        {
            Code = "USD",
            Name = "US Dollar",
            Symbol = "$",
            ExchangeRate = 1m,
            IsBaseCurrency = true
        };
        dto.IsBaseCurrency.Should().BeTrue();
    }
}

public class InventoryStockAndWarehouseTests
{
    [Fact]
    public void StockDto_Should_Calculate_Available()
    {
        var dto = new StockDto { Quantity = 200, ReservedQuantity = 50 };
        dto.AvailableQuantity.Should().Be(150);
    }

    [Fact]
    public void ProductStockDto_Should_Calculate_Available()
    {
        var dto = new ProductStockDto { Quantity = 300, ReservedQuantity = 100 };
        dto.AvailableQuantity.Should().Be(200);
    }

    [Fact]
    public void WarehouseDto_Should_Set_Values()
    {
        var dto = new WarehouseDto
        {
            Code = "WH001",
            Name = "Main Warehouse",
            TotalCapacity = 10000,
            UsedCapacity = 7500,
            ZoneCount = 5,
            IsActive = true
        };
        dto.UsedCapacity.Should().Be(7500);
    }

    [Fact]
    public void WarehouseZoneDto_Should_Set_Values()
    {
        var dto = new WarehouseZoneDto
        {
            Code = "ZN001",
            Name = "Storage Zone A",
            ZoneType = "Storage",
            Capacity = 5000,
            UsedCapacity = 3000
        };
        dto.UsedCapacity.Should().Be(3000);
    }
}

public class SalesCustomerAndOrderTests
{
    [Fact]
    public void CustomerContactDto_Should_Calculate_FullName()
    {
        var dto = new CustomerContactDto { FirstName = "John", LastName = "Doe" };
        dto.FullName.Should().Be("John Doe");
    }

    [Fact]
    public void SalesInvoiceDto_Should_Calculate_Balance()
    {
        var dto = new SalesInvoiceDto { Amount = 500m, PaidAmount = 300m };
        dto.Balance.Should().Be(200m);
    }

    [Fact]
    public void CustomerPaymentDto_Should_Set_Values()
    {
        var dto = new CustomerPaymentDto
        {
            PaymentNumber = "PAY001",
            Amount = 1000m,
            PaymentMethod = "BankTransfer"
        };
        dto.Amount.Should().Be(1000m);
    }

    [Fact]
    public void CustomerActivityDto_Should_Set_Values()
    {
        var dto = new CustomerActivityDto
        {
            Date = DateTime.UtcNow,
            ActivityType = "Call",
            Description = "Follow up call"
        };
        dto.ActivityType.Should().Be("Call");
    }
}

public class ProjectManagementComprehensiveTests
{
    [Fact]
    public void ProjectSummaryDto_Should_Set_Values()
    {
        var dto = new ProjectSummaryDto
        {
            Name = "Test Project",
            Budget = 50000m,
            SpentAmount = 25000m
        };
        dto.RemainingBudget.Should().Be(25000m);
    }

    [Fact]
    public void GanttTaskDto_Should_Set_Values()
    {
        var dto = new GanttTaskDto
        {
            Id = Guid.NewGuid(),
            Name = "Design Phase",
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(30),
            Progress = 50m
        };
        dto.Progress.Should().Be(50m);
    }

    [Fact]
    public void GanttDependencyDto_Should_Set_Values()
    {
        var dto = new GanttDependencyDto
        {
            FromTaskId = Guid.NewGuid(),
            ToTaskId = Guid.NewGuid(),
            Type = "FinishToStart"
        };
        dto.Type.Should().Be("FinishToStart");
    }

    [Fact]
    public void ProjectReportDto_Should_Set_Values()
    {
        var dto = new ProjectReportDto
        {
            ReportName = "Status Report",
            ReportType = "Status",
            ProjectId = Guid.NewGuid()
        };
        dto.ReportType.Should().Be("Status");
    }
}

public class ReportingDashboardAndWidgetTests
{
    [Fact]
    public void DashboardMetricDto_Should_Set_Values()
    {
        var dto = new DashboardMetricDto
        {
            Name = "Revenue",
            Value = 100000m,
            PreviousValue = 90000m,
            ChangePercentage = 11.11m,
            Trend = "Up"
        };
        dto.Trend.Should().Be("Up");
    }

    [Fact]
    public void ChartDataDto_Should_Set_Values()
    {
        var dto = new ChartDataDto
        {
            Label = "January",
            Value = 50000m,
            Color = "#4CAF50"
        };
        dto.Color.Should().Be("#4CAF50");
    }

    [Fact]
    public void DateRangeDto_Should_Set_Values()
    {
        var start = DateTime.UtcNow;
        var end = start.AddMonths(3);
        var dto = new DateRangeDto
        {
            StartDate = start,
            EndDate = end,
            Period = "Quarter"
        };
        dto.Period.Should().Be("Quarter");
    }
}
