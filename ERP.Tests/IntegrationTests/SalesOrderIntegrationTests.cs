using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class SalesOrderIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly SalesOrderRepository _repository;
    public SalesOrderIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new SalesOrderRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddSalesOrder()
    {
        var order = new SalesOrder { OrderNumber = "SO001", CustomerId = Guid.NewGuid(), OrderDate = DateTime.UtcNow, Status = SalesOrderStatus.Draft };
        var result = await _repository.AddAsync(order);
        Assert.NotNull(result);
        Assert.Equal("SO001", result.OrderNumber);
    }
}
