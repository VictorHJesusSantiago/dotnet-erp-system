using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.CRM;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class LeadIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly LeadRepository _repository;
    public LeadIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new LeadRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddLead()
    {
        var lead = new Lead { FirstName = "John", LastName = "Doe", Email = "john@test.com", Status = LeadStatus.New, Source = LeadSource.Website };
        var result = await _repository.AddAsync(lead);
        Assert.NotNull(result);
        Assert.Equal("John", result.FirstName);
    }
}
