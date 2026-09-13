using FluentAssertions;
using ERP.Application.Features.Sales.Customers.Commands;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;

    public CustomerServiceTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturnNewCustomer()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "Acme Corp", "acme@example.com", "1234567890",
            "https://acme.com", "Manufacturing", "TAX123",
            new Application.DTOs.Sales.AddressDto { Street1 = "123 Main St", City = "New York", Country = "US" },
            null, "Important customer");

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = Guid.NewGuid() });

        var handler = new CreateCustomerHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateCustomer_WithInvalidEmail_ShouldFailValidation()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "Acme Corp", "invalid-email", null, null, null, null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Email");
    }

    [Fact]
    public async Task DeleteCustomer_ShouldThrow_WhenNotFound()
    {
        var customerId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var handler = new DeleteCustomerHandler(_repositoryMock.Object);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DeleteCustomerCommand(customerId), CancellationToken.None));
    }

    [Fact]
    public async Task CreateCustomer_WithEmptyName_ShouldFailValidation()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "", null, null, null, null, null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }
}
