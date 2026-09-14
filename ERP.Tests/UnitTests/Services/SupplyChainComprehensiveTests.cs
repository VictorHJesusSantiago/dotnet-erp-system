using ERP.Application.DTOs.SupplyChain;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class SupplierTests
{
    [Fact]
    public void SupplierDto_Should_Have_Correct_Fields()
    {
        var supplier = new SupplierDto
        {
            Id = Guid.NewGuid(),
            SupplierCode = "SUP001",
            Name = "Steel Corp",
            Email = "orders@steelcorp.com",
            Phone = "+1-555-987-6543",
            Website = "https://steelcorp.com",
            ContactPerson = "Robert Johnson",
            PaymentTermsDays = 45,
            LeadTimeDays = 14,
            Rating = 4.5m,
            IsActive = true
        };
        supplier.SupplierCode.Should().Be("SUP001");
        supplier.Rating.Should().Be(4.5m);
    }

    [Fact]
    public void SupplierDetailDto_Should_Have_All_Fields()
    {
        var supplier = new SupplierDetailDto
        {
            Id = Guid.NewGuid(),
            SupplierCode = "SUP001",
            Name = "Steel Corp",
            Email = "orders@steelcorp.com",
            Phone = "+1-555-987-6543",
            Website = "https://steelcorp.com",
            ContactPerson = "Robert Johnson",
            Address = new AddressDto
            {
                Street = "456 Industrial Blvd",
                City = "Pittsburgh",
                State = "PA",
                ZipCode = "15201",
                Country = "USA"
            },
            PaymentTermsDays = 45,
            LeadTimeDays = 14,
            Rating = 4.5m,
            BankAccount = "XXXX-XXXX-1234",
            TaxId = "US-87654321",
            Certifications = new List<string> { "ISO 9001", "ISO 14001" },
            Products = new List<SupplierProductDto>(),
            IsActive = true
        };
        supplier.Certifications.Should().HaveCount(2);
        supplier.Products.Should().BeEmpty();
    }

    [Fact]
    public void SupplierDto_Should_Support_Various_Ratings()
    {
        var ratings = new[] { 1m, 2m, 3m, 4m, 5m };
        foreach (var rating in ratings)
        {
            var dto = new SupplierDto { Rating = rating };
            dto.Rating.Should().Be(rating);
        }
    }
}

public class SupplierProductTests
{
    [Fact]
    public void SupplierProductDto_Should_Have_Correct_Fields()
    {
        var product = new SupplierProductDto
        {
            Id = Guid.NewGuid(),
            SupplierId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ProductName = "Steel Sheet",
            SupplierSKU = "SC-SS-001",
            UnitPrice = 25.00m,
            MinimumOrderQuantity = 100,
            LeadTimeDays = 7,
            LastPurchaseDate = DateTime.UtcNow.AddMonths(-1),
            IsActive = true
        };
        product.SupplierSKU.Should().Be("SC-SS-001");
        product.MinimumOrderQuantity.Should().Be(100);
    }
}

public class PurchaseOrderTests
{
    [Fact]
    public void PurchaseOrderDto_Should_Have_Correct_Fields()
    {
        var po = new PurchaseOrderDto
        {
            Id = Guid.NewGuid(),
            PONumber = "PO001",
            SupplierId = Guid.NewGuid(),
            SupplierName = "Steel Corp",
            OrderDate = DateTime.UtcNow,
            ExpectedDeliveryDate = DateTime.UtcNow.AddDays(14),
            SubTotal = 5000m,
            TaxAmount = 750m,
            TotalAmount = 5750m,
            Status = "Confirmed",
            WarehouseId = Guid.NewGuid(),
            WarehouseName = "Main Warehouse"
        };
        po.PONumber.Should().Be("PO001");
        po.TotalAmount.Should().Be(5750m);
    }

    [Fact]
    public void PurchaseOrderDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "Draft", "Submitted", "Confirmed", "Shipped", "Received", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new PurchaseOrderDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }

    [Fact]
    public void PurchaseOrderDetailDto_Should_Have_All_Fields()
    {
        var po = new PurchaseOrderDetailDto
        {
            Id = Guid.NewGuid(),
            PONumber = "PO001",
            SupplierId = Guid.NewGuid(),
            SupplierName = "Steel Corp",
            OrderDate = DateTime.UtcNow,
            ExpectedDeliveryDate = DateTime.UtcNow.AddDays(14),
            ActualDeliveryDate = DateTime.UtcNow.AddDays(13),
            SubTotal = 5000m,
            TaxAmount = 750m,
            DiscountAmount = 200m,
            TotalAmount = 5550m,
            Status = "Received",
            PaymentStatus = "Pending",
            WarehouseId = Guid.NewGuid(),
            WarehouseName = "Main Warehouse",
            Items = new List<PurchaseOrderItemDetailDto>
            {
                new PurchaseOrderItemDetailDto { ProductName = "Steel Sheet", Quantity = 100, UnitPrice = 25.00m, Total = 2500m },
                new PurchaseOrderItemDetailDto { ProductName = "Aluminum Bar", Quantity = 50, UnitPrice = 50.00m, Total = 2500m }
            },
            Notes = "Urgent delivery"
        };
        po.Items.Should().HaveCount(2);
        po.ActualDeliveryDate.Should().NotBeNull();
    }
}

public class PurchaseOrderItemTests
{
    [Fact]
    public void PurchaseOrderItemDetailDto_Should_Have_Correct_Fields()
    {
        var item = new PurchaseOrderItemDetailDto
        {
            Id = Guid.NewGuid(),
            PurchaseOrderId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            ProductName = "Steel Sheet",
            Quantity = 100,
            ReceivedQuantity = 100,
            UnitPrice = 25.00m,
            Discount = 0m,
            Tax = 3.75m,
            Total = 2503.75m,
            Notes = "High grade steel"
        };
        item.ProductName.Should().Be("Steel Sheet");
        item.ReceivedQuantity.Should().Be(100);
    }

    [Fact]
    public void PurchaseOrderItemDetailDto_Should_Handle_Partial_Receipt()
    {
        var item = new PurchaseOrderItemDetailDto
        {
            Quantity = 100,
            ReceivedQuantity = 75
        };
        var pending = item.Quantity - item.ReceivedQuantity;
        pending.Should().Be(25);
    }
}

public class GoodsReceiptTests
{
    [Fact]
    public void GoodsReceiptDto_Should_Have_Correct_Fields()
    {
        var receipt = new GoodsReceiptDto
        {
            Id = Guid.NewGuid(),
            ReceiptNumber = "GR001",
            PurchaseOrderId = Guid.NewGuid(),
            PONumber = "PO001",
            SupplierName = "Steel Corp",
            ReceivedDate = DateTime.UtcNow,
            ReceivedBy = "John Doe",
            WarehouseName = "Main Warehouse",
            Status = "Completed",
            Items = new List<GoodsReceiptItemDto>
            {
                new GoodsReceiptItemDto { ProductName = "Steel Sheet", OrderedQuantity = 100, ReceivedQuantity = 100, Condition = "Good" }
            }
        };
        receipt.ReceiptNumber.Should().Be("GR001");
        receipt.Items.Should().HaveCount(1);
    }

    [Fact]
    public void GoodsReceiptItemDto_Should_Handle_Conditions()
    {
        var conditions = new[] { "Good", "Damaged", "Partial", "Rejected" };
        foreach (var condition in conditions)
        {
            var item = new GoodsReceiptItemDto { Condition = condition };
            item.Condition.Should().Be(condition);
        }
    }
}

public class SupplierPerformanceTests
{
    [Fact]
    public void SupplierPerformanceDto_Should_Have_Correct_Fields()
    {
        var perf = new SupplierPerformanceDto
        {
            SupplierId = Guid.NewGuid(),
            SupplierName = "Steel Corp",
            TotalOrders = 50,
            OnTimeDeliveryRate = 92m,
            QualityRating = 4.5m,
            AverageLeadTime = 12,
            TotalPurchases = 250000m,
            DefectRate = 2.5m,
            ResponseTimeHours = 4
        };
        perf.OnTimeDeliveryRate.Should().Be(92m);
        perf.DefectRate.Should().Be(2.5m);
    }
}
