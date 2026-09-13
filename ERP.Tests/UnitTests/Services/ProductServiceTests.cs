using FluentAssertions;
using ERP.Application.Features.Inventory.Products.Commands;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<IStockRepository> _stockRepositoryMock;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _stockRepositoryMock = new Mock<IStockRepository>();
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnNewProduct()
    {
        var command = new CreateProductCommand(
            "SKU001", "Test Product", "Description", null, "Brand", "Model",
            "1234567890", 29.99m, 15.00m, "USD", "Piece", 10, 50, false, false);

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product { Id = Guid.NewGuid() });

        var handler = new CreateProductHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProduct_WithZeroPrice_ShouldFailValidation()
    {
        var command = new CreateProductCommand(
            "SKU001", "Test Product", "Description", null, null, null,
            null, 0m, null, "USD", "Piece", 10, 50, false, false);

        var validator = new CreateProductCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "UnitPrice");
    }

    [Fact]
    public async Task TransferStock_ShouldFail_WhenSameWarehouse()
    {
        var warehouseId = Guid.NewGuid();
        var command = new TransferStockCommand(
            Guid.NewGuid(), warehouseId, warehouseId, 10, null, null);

        var validator = new TransferStockCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "ToWarehouseId");
    }

    [Fact]
    public async Task CreateProduct_WithNegativeReorderLevel_ShouldFailValidation()
    {
        var command = new CreateProductCommand(
            "SKU001", "Test Product", null, null, null, null,
            null, 29.99m, null, "USD", "Piece", -1, 50, false, false);

        var validator = new CreateProductCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "ReorderLevel");
    }

    [Fact]
    public async Task DeleteProduct_ShouldThrow_WhenNotFound()
    {
        var productId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new DeleteProductHandler(_repositoryMock.Object);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DeleteProductCommand(productId), CancellationToken.None));
    }
}
