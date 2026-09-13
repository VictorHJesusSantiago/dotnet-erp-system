using ERP.Domain.Entities.Manufacturing;

namespace ERP.Tests.Factories;

public static class WorkOrderFactory
{
    public static WorkOrder CreateWorkOrder(string orderNumber = "WO001")
    {
        return new WorkOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = orderNumber,
            ProductCode = "PROD001",
            ProductName = "Test Product",
            PlannedQuantity = 100,
            PlannedStartDate = DateTime.UtcNow,
            PlannedEndDate = DateTime.UtcNow.AddDays(7),
            BOMId = Guid.NewGuid(),
            Status = WorkOrderStatus.Draft,
            Priority = WorkOrderPriority.Medium
        };
    }
}
