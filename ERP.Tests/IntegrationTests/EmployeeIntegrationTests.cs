using ERP.Infrastructure.Data;
using ERP.Infrastructure.Repositories;
using ERP.Domain.Entities.HR;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ERP.Tests.IntegrationTests;

public class EmployeeIntegrationTests
{
    private readonly ApplicationDbContext _context;
    private readonly EmployeeRepository _repository;
    public EmployeeIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        _context = new ApplicationDbContext(options);
        _repository = new EmployeeRepository(_context);
    }
    [Fact]
    public async Task Add_ShouldAddEmployee()
    {
        var employee = new Employee { EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe", Email = "john@test.com", DepartmentId = Guid.NewGuid(), PositionId = Guid.NewGuid(), Status = EmployeeStatus.Active };
        var result = await _repository.AddAsync(employee);
        Assert.NotNull(result);
        Assert.Equal("EMP001", result.EmployeeCode);
    }
    [Fact]
    public async Task GetAll_ShouldReturnEmployees()
    {
        await _repository.AddAsync(new Employee { EmployeeCode = "EMP002", FirstName = "Jane", LastName = "Smith", Email = "jane@test.com", DepartmentId = Guid.NewGuid(), PositionId = Guid.NewGuid(), Status = EmployeeStatus.Active });
        var result = await _repository.GetAllAsync();
        Assert.NotEmpty(result);
    }
    [Fact]
    public async Task GetById_ShouldReturnEmployee()
    {
        var employee = await _repository.AddAsync(new Employee { EmployeeCode = "EMP003", FirstName = "Bob", LastName = "Jones", Email = "bob@test.com", DepartmentId = Guid.NewGuid(), PositionId = Guid.NewGuid(), Status = EmployeeStatus.Active });
        var result = await _repository.GetByIdAsync(employee.Id);
        Assert.NotNull(result);
    }
}
