using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class DocumentIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly DocumentRepository _repository;
    public DocumentIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new DocumentRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddDocument()
    {
        var doc = new Document { Title = "Test Document", FileName = "test.pdf", DocumentTypeId = Guid.NewGuid(), Status = DocumentStatus.Draft };
        var result = await _repository.AddAsync(doc);
        Assert.NotNull(result);
        Assert.Equal("Test Document", result.Title);
    }
}
