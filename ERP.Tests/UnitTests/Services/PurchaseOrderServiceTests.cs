using FluentAssertions;
using ERP.Application.Features.SupplyChain.PurchaseOrders.Commands;
using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class PurchaseOrderServiceTests
{
    private readonly Mock<IPurchaseOrderRepository> _repositoryMock;

    public PurchaseOrderServiceTests()
    {
        _repositoryMock = new Mock<IPurchaseOrderRepository>();
    }

    [Fact]
    public async Task CreatePurchaseOrder_ShouldReturnNewOrder()
    {
        var command = new CreatePurchaseOrderCommand(
            Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(14),
            "123 Main St", "123 Main St", "Net 30", "Test PO",
            new List<PurchaseOrderItemCommand>
            {
                new PurchaseOrderItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    Description = "Widget",
                    Quantity = 100,
                    UnitPrice = 5.99m,
                    Discount = 0,
                    TaxRate = 0.15m
                }
            });

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PurchaseOrder { Id = Guid.NewGuid() });

        var handler = new CreatePurchaseOrderHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreatePurchaseOrder_WithNoItems_ShouldFailValidation()
    {
        var command = new CreatePurchaseOrderCommand(
            Guid.NewGuid(), DateTime.UtcNow, null, null, null, null, null,
            new List<PurchaseOrderItemCommand>());

        var validator = new CreatePurchaseOrderCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Items");
    }

    [Fact]
    public async Task DeletePurchaseOrder_ShouldThrow_WhenNotFound()
    {
        var orderId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PurchaseOrder?)null);

        var handler = new DeletePurchaseOrderHandler(_repositoryMock.Object);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DeletePurchaseOrderCommand(orderId), CancellationToken.None));
    }
}
