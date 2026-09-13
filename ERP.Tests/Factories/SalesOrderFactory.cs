using ERP.Domain.Entities.Sales;

namespace ERP.Tests.Factories;

public static class SalesOrderFactory
{
    public static SalesOrder CreateSalesOrder(string orderNumber = "SO001")
    {
        return new SalesOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = orderNumber,
            CustomerId = Guid.NewGuid(),
            OrderDate = DateTime.UtcNow,
            Status = SalesOrderStatus.Draft,
            SubTotal = 1000,
            TaxAmount = 100,
            TotalAmount = 1100,
            Currency = "USD"
        };
    }
}
