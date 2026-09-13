using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class CustomerIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly CustomerRepository _repository;
    public CustomerIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new CustomerRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddCustomer()
    {
        var customer = new Customer { Code = "CUST001", Name = "Test Customer", Status = CustomerStatus.Active };
        var result = await _repository.AddAsync(customer);
        Assert.NotNull(result);
        Assert.Equal("CUST001", result.Code);
    }
}
