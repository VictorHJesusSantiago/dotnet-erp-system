using FluentAssertions;
using ERP.Application.Features.HR.Employees.Commands;
using ERP.Domain.Entities.HR;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IMediator> _mediatorMock;

    public EmployeeServiceTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _mediatorMock = new Mock<IMediator>();
    }

    [Fact]
    public async Task CreateEmployee_ShouldReturnNewEmployeeId()
    {
        var command = new CreateEmployeeCommand(
            "EMP001", "John", "Doe", "john@example.com", "1234567890",
            null, null, null, DateTime.UtcNow.AddYears(-1), "FullTime", 50000m);

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Employee { Id = Guid.NewGuid() });

        var handler = new CreateEmployeeHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetEmployee_ShouldReturnEmployee_WhenExists()
    {
        var employeeId = Guid.NewGuid();
        var employee = new Employee
        {
            Id = employeeId,
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            IsActive = true
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        _repositoryMock.Verify(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteEmployee_ShouldThrow_WhenNotFound()
    {
        var employeeId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var handler = new DeleteEmployeeHandler(_repositoryMock.Object);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DeleteEmployeeCommand(employeeId), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateEmployee_ShouldUpdateFields()
    {
        var employeeId = Guid.NewGuid();
        var employee = new Employee
        {
            Id = employeeId,
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var command = new UpdateEmployeeCommand(
            employeeId, "Jane", "Smith", "jane@example.com", null,
            null, null, null, "Active", 60000m);

        var handler = new UpdateEmployeeHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        employee.FirstName.Should().Be("Jane");
        employee.LastName.Should().Be("Smith");
        _repositoryMock.Verify(x => x.UpdateAsync(employee, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ArchiveEmployee_ShouldSetArchivedFlag()
    {
        var employeeId = Guid.NewGuid();
        var employee = new Employee
        {
            Id = employeeId,
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var handler = new ArchiveEmployeeHandler(_repositoryMock.Object);
        var result = await handler.Handle(
            new ArchiveEmployeeCommand(employeeId, "Redundancy"), CancellationToken.None);

        employee.IsArchived.Should().BeTrue();
        employee.ArchivedAt.Should().NotBeNull();
        employee.ArchiveReason.Should().Be("Redundancy");
    }

    [Fact]
    public async Task RestoreEmployee_ShouldClearArchivedFlag()
    {
        var employeeId = Guid.NewGuid();
        var employee = new Employee
        {
            Id = employeeId,
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            IsArchived = true,
            ArchivedAt = DateTime.UtcNow,
            ArchiveReason = "Redundancy"
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var handler = new RestoreEmployeeHandler(_repositoryMock.Object);
        var result = await handler.Handle(new RestoreEmployeeCommand(employeeId), CancellationToken.None);

        employee.IsArchived.Should().BeFalse();
        employee.ArchivedAt.Should().BeNull();
        employee.ArchiveReason.Should().BeNull();
    }
}
