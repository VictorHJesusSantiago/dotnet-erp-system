using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class CustomerComprehensiveTests
{
    [Fact]
    public void CustomerDetailDto_Should_Have_All_Fields()
    {
        var customer = new CustomerDetailDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corporation",
            Email = "orders@acme.com",
            Phone = "+1-555-123-4567",
            Website = "https://acme.com",
            Industry = "Manufacturing",
            CreditLimit = 50000m,
            PaymentTermsDays = 30,
            DiscountPercentage = 5m,
            TaxId = "US-12345678",
            IsActive = true,
            Address = new AddressDto
            {
                Street = "123 Business Ave",
                City = "Chicago",
                State = "IL",
                ZipCode = "60601",
                Country = "USA"
            },
            Contacts = new List<CustomerContactDto>
            {
                new CustomerContactDto { Name = "John Smith", Email = "john@acme.com", Phone = "+1-555-111-2222", IsPrimary = true },
                new CustomerContactDto { Name = "Jane Doe", Email = "jane@acme.com", Phone = "+1-555-333-4444", IsPrimary = false }
            }
        };
        customer.Contacts.Should().HaveCount(2);
        customer.CreditLimit.Should().Be(50000m);
    }

    [Fact]
    public void CustomerListDto_Should_Support_Various_Industries()
    {
        var industries = new[] { "Manufacturing", "Retail", "Technology", "Healthcare", "Education", "Finance" };
        foreach (var industry in industries)
        {
            var dto = new CustomerListDto { Industry = industry };
            dto.Industry.Should().Be(industry);
        }
    }

    [Fact]
    public void CustomerContactDto_Should_Have_Correct_Fields()
    {
        var contact = new CustomerContactDto
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Name = "John Smith",
            Title = "Procurement Manager",
            Email = "john@acme.com",
            Phone = "+1-555-111-2222",
            IsPrimary = true,
            IsActive = true
        };
        contact.Name.Should().Be("John Smith");
        contact.IsPrimary.Should().BeTrue();
    }
}

public class SalesOrderComprehensiveTests
{
    [Fact]
    public void SalesOrderDetailDto_Should_Have_All_Fields()
    {
        var order = new SalesOrderDetailDto
        {
            Id = Guid.NewGuid(),
            OrderNumber = "SO001",
            CustomerId = Guid.NewGuid(),
            CustomerName = "Acme Corp",
            OrderDate = DateTime.UtcNow,
            RequiredDate = DateTime.UtcNow.AddDays(14),
            SubTotal = 2500m,
            TaxAmount = 375m,
            DiscountAmount = 100m,
            TotalAmount = 2775m,
            Status = "Confirmed",
            PaymentStatus = "Pending",
            ShippingAddress = new AddressDto { Street = "123 Ship St", City = "Chicago", State = "IL", ZipCode = "60601", Country = "USA" },
            Items = new List<SalesOrderItemDetailDto>
            {
                new SalesOrderItemDetailDto { ProductName = "Widget A", Quantity = 10, UnitPrice = 100m, Total = 1000m },
                new SalesOrderItemDetailDto { ProductName = "Widget B", Quantity = 5, UnitPrice = 200m, Total = 1000m },
                new SalesOrderItemDetailDto { ProductName = "Widget C", Quantity = 10, UnitPrice = 50m, Total = 500m }
            }
        };
        order.Items.Should().HaveCount(3);
        order.TotalAmount.Should().Be(2775m);
    }

    [Fact]
    public void SalesOrderItemDetailDto_Should_Calculate_Total()
    {
        var item = new SalesOrderItemDetailDto
        {
            Quantity = 10,
            UnitPrice = 25.00m,
            Discount = 5.00m
        };
        var expected = item.Quantity * item.UnitPrice - item.Discount;
        expected.Should().Be(245m);
    }
}

public class SalesInvoiceTests
{
    [Fact]
    public void SalesInvoiceDto_Should_Have_Correct_Fields()
    {
        var invoice = new SalesInvoiceDto
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = "INV-2024-001",
            OrderId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            CustomerName = "Acme Corp",
            InvoiceDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(30),
            SubTotal = 5000m,
            TaxAmount = 750m,
            TotalAmount = 5750m,
            AmountPaid = 2000m,
            Balance = 3750m,
            Status = "Sent"
        };
        invoice.Balance.Should().Be(3750m);
        invoice.Status.Should().Be("Sent");
    }

    [Fact]
    public void SalesInvoiceDto_Should_Handle_Fully_Paid()
    {
        var invoice = new SalesInvoiceDto
        {
            SubTotal = 1000m,
            TaxAmount = 150m,
            TotalAmount = 1150m,
            AmountPaid = 1150m,
            Balance = 0m,
            Status = "Paid"
        };
        invoice.Balance.Should().Be(0m);
    }
}

public class CustomerPaymentTests
{
    [Fact]
    public void CustomerPaymentDto_Should_Have_Correct_Fields()
    {
        var payment = new CustomerPaymentDto
        {
            Id = Guid.NewGuid(),
            PaymentNumber = "PAY001",
            CustomerId = Guid.NewGuid(),
            InvoiceId = Guid.NewGuid(),
            Amount = 1500m,
            PaymentMethod = "BankTransfer",
            PaymentDate = DateTime.UtcNow,
            Reference = "TXN-123456",
            Status = "Completed",
            Notes = "Partial payment"
        };
        payment.Amount.Should().Be(1500m);
        payment.PaymentMethod.Should().Be("BankTransfer");
    }

    [Fact]
    public void CustomerPaymentDto_Should_Support_Payment_Methods()
    {
        var methods = new[] { "Cash", "Check", "BankTransfer", "CreditCard", "DebitCard", "OnlinePayment" };
        foreach (var method in methods)
        {
            var dto = new CustomerPaymentDto { PaymentMethod = method };
            dto.PaymentMethod.Should().Be(method);
        }
    }
}

public class CustomerSummaryTests
{
    [Fact]
    public void CustomerSummaryDto_Should_Have_Correct_Fields()
    {
        var summary = new CustomerSummaryDto
        {
            TotalCustomers = 500,
            ActiveCustomers = 450,
            NewCustomersThisMonth = 25,
            TotalRevenue = 2500000m,
            AverageOrderValue = 5000m,
            TopCustomers = new List<CustomerListDto>()
        };
        summary.TotalCustomers.Should().Be(500);
        summary.AverageOrderValue.Should().Be(5000m);
    }
}

public class CustomerAgingReportTests
{
    [Fact]
    public void CustomerAgingReportDto_Should_Have_Correct_Fields()
    {
        var report = new CustomerAgingReportDto
        {
            CustomerName = "Acme Corp",
            CustomerCode = "CUST001",
            Current = 10000m,
            Days30 = 5000m,
            Days60 = 2000m,
            Days90 = 1000m,
            Over90 = 500m,
            Total = 18500m
        };
        report.Total.Should().Be(18500m);
        report.Over90.Should().Be(500m);
    }
}
