using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class ProjectIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly ProjectRepository _repository;
    public ProjectIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new ProjectRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddProject()
    {
        var project = new Project { Code = "PRJ001", Name = "Test Project", Budget = 100000, Status = ProjectStatus.Planning, ProjectManagerId = "mgr1" };
        var result = await _repository.AddAsync(project);
        Assert.NotNull(result);
        Assert.Equal("PRJ001", result.Code);
    }
}
