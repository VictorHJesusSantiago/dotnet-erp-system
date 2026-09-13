using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class WorkOrderIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly WorkOrderRepository _repository;
    public WorkOrderIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new WorkOrderRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddWorkOrder()
    {
        var wo = new WorkOrder { OrderNumber = "WO001", Status = WorkOrderStatus.Draft, PlannedQuantity = 100, BOMId = Guid.NewGuid() };
        var result = await _repository.AddAsync(wo);
        Assert.NotNull(result);
        Assert.Equal("WO001", result.OrderNumber);
    }
}
