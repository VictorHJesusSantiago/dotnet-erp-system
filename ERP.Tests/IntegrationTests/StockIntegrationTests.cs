using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class StockIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly StockRepository _repository;
    public StockIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new StockRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddStock()
    {
        var stock = new Stock { ProductId = Guid.NewGuid(), WarehouseId = Guid.NewGuid(), QuantityOnHand = 100, UnitCost = 10 };
        var result = await _repository.AddAsync(stock);
        Assert.NotNull(result);
        Assert.Equal(100, result.QuantityOnHand);
    }
}
