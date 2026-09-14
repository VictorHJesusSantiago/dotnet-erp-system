using ERP.Application.Services;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Exceptions;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class StockServiceTests
{
    private readonly Mock<IStockRepository> _mockRepo;
    private readonly StockService _service;
    public StockServiceTests()
    {
        _mockRepo = new Mock<IStockRepository>();
        _service = new StockService(_mockRepo.Object);
    }
    [Fact]
    public async Task ReceiveStock_ShouldCreateNewStock()
    {
        _mockRepo.Setup(r => r.GetByProductAndWarehouseAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync((Stock?)null);
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Stock>())).ReturnsAsync(new Stock());
        await _service.ReceiveStockAsync(Guid.NewGuid(), Guid.NewGuid(), 100, 10);
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Stock>()), Times.Once);
    }
    [Fact]
    public async Task ReceiveStock_ShouldUpdateExistingStock()
    {
        var stock = new Stock { QuantityOnHand = 50 };
        _mockRepo.Setup(r => r.GetByProductAndWarehouseAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync(stock);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Stock>())).Returns(Task.CompletedTask);
        await _service.ReceiveStockAsync(Guid.NewGuid(), Guid.NewGuid(), 100, 10);
        Assert.Equal(150, stock.QuantityOnHand);
    }
    [Fact]
    public async Task IssueStock_ShouldThrow_WhenInsufficientStock()
    {
        var stock = new Stock { QuantityOnHand = 10 };
        _mockRepo.Setup(r => r.GetByProductAndWarehouseAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync(stock);
        await Assert.ThrowsAsync<InsufficientStockException>(() => _service.IssueStockAsync(Guid.NewGuid(), Guid.NewGuid(), 50));
    }
}
