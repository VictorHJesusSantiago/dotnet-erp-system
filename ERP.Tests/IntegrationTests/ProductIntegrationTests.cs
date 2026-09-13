using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class ProductIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly ProductRepository _repository;
    public ProductIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new ProductRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddProduct()
    {
        var product = new Product { SKU = "SKU001", Name = "Test Product", CostPrice = 10, SellingPrice = 20, Status = ProductStatus.Active };
        var result = await _repository.AddAsync(product);
        Assert.NotNull(result);
        Assert.Equal("SKU001", result.SKU);
    }
    [Fact]
    public async Task GetBySKU_ShouldReturnProduct()
    {
        await _repository.AddAsync(new Product { SKU = "SKU002", Name = "Another Product", CostPrice = 15, SellingPrice = 30, Status = ProductStatus.Active });
        var result = await _repository.GetBySKUAsync("SKU002");
        Assert.NotNull(result);
    }
}
