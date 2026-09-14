using FluentAssertions;
using ERP.Application.Features.Sales.Orders.Commands;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class SalesOrderServiceTests
{
    private readonly Mock<IOrderRepository> _repositoryMock;

    public SalesOrderServiceTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
    }

    [Fact]
    public async Task CreateSalesOrder_ShouldReturnNewOrder()
    {
        var command = new CreateSalesOrderCommand(
            Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(7),
            "123 Main St", "123 Main St", "Test order",
            new List<SalesOrderItemDto>
            {
                new SalesOrderItemDto
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Widget",
                    Quantity = 10,
                    UnitPrice = 29.99m,
                    Discount = 0,
                    TaxRate = 0.15m
                }
            });

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<SalesOrder>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SalesOrder { Id = Guid.NewGuid() });

        var handler = new CreateSalesOrderHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<SalesOrder>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateSalesOrder_WithNoItems_ShouldFailValidation()
    {
        var command = new CreateSalesOrderCommand(
            Guid.NewGuid(), DateTime.UtcNow, null, null, null, null,
            new List<SalesOrderItemDto>());

        var validator = new CreateSalesOrderCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Items");
    }

    [Fact]
    public async Task CreateSalesOrder_WithNegativeQuantity_ShouldFailValidation()
    {
        var command = new CreateSalesOrderCommand(
            Guid.NewGuid(), DateTime.UtcNow, null, null, null, null,
            new List<SalesOrderItemDto>
            {
                new SalesOrderItemDto
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Widget",
                    Quantity = -5,
                    UnitPrice = 29.99m
                }
            });

        var validator = new CreateSalesOrderCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Items[0].Quantity");
    }

    [Fact]
    public async Task DeleteSalesOrder_ShouldThrow_WhenNotFound()
    {
        var orderId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((SalesOrder?)null);

        var handler = new DeleteSalesOrderHandler(_repositoryMock.Object);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DeleteSalesOrderCommand(orderId), CancellationToken.None));
    }
}
