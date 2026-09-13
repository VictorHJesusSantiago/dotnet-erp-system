using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class AccountIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly AccountRepository _repository;
    public AccountIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new AccountRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddAccount()
    {
        var account = new Account { Code = "1000", Name = "Cash", Type = AccountType.Asset, SubType = AccountSubType.CurrentAsset };
        var result = await _repository.AddAsync(account);
        Assert.NotNull(result);
        Assert.Equal("1000", result.Code);
    }
    [Fact]
    public async Task GetByCode_ShouldReturnAccount()
    {
        await _repository.AddAsync(new Account { Code = "2000", Name = "Accounts Payable", Type = AccountType.Liability });
        var result = await _repository.GetByCodeAsync("2000");
        Assert.NotNull(result);
    }
}
