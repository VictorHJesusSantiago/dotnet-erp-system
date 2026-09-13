using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.SupplyChain;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class PurchaseOrderIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly PurchaseOrderRepository _repository;
    public PurchaseOrderIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new PurchaseOrderRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddPurchaseOrder()
    {
        var order = new PurchaseOrder { OrderNumber = "PO001", SupplierId = Guid.NewGuid(), Status = PurchaseOrderStatus.Draft };
        var result = await _repository.AddAsync(order);
        Assert.NotNull(result);
        Assert.Equal("PO001", result.OrderNumber);
    }
}
