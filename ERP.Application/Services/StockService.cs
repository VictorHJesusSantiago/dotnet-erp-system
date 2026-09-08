using ERP.Application.Interfaces;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Exceptions;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class StockService : IStockService
{
    private readonly IStockRepository _stockRepository;
    public StockService(IStockRepository stockRepository) => _stockRepository = stockRepository;
    public async Task<Stock?> GetByIdAsync(Guid id) => await _stockRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Stock>> GetByWarehouseAsync(Guid warehouseId) =>
        await _stockRepository.GetByWarehouseAsync(warehouseId);
    public async Task<Stock?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId) =>
        await _stockRepository.GetByProductAndWarehouseAsync(productId, warehouseId);
    public async Task ReceiveStockAsync(Guid productId, Guid warehouseId, decimal quantity, decimal unitCost)
    {
        var stock = await _stockRepository.GetByProductAndWarehouseAsync(productId, warehouseId);
        if (stock == null)
        {
            stock = new Stock { ProductId = productId, WarehouseId = warehouseId, QuantityOnHand = quantity, UnitCost = unitCost, Status = StockStatus.Available };
            await _stockRepository.AddAsync(stock);
        }
        else
        {
            stock.QuantityOnHand += quantity;
            stock.LastReceivedDate = DateTime.UtcNow;
            await _stockRepository.UpdateAsync(stock);
        }
    }
    public async Task IssueStockAsync(Guid productId, Guid warehouseId, decimal quantity)
    {
        var stock = await _stockRepository.GetByProductAndWarehouseAsync(productId, warehouseId);
        if (stock == null || stock.QuantityOnHand < quantity)
            throw new InsufficientStockException("N/A", quantity, stock?.QuantityOnHand ?? 0);
        stock.QuantityOnHand -= quantity;
        stock.LastIssuedDate = DateTime.UtcNow;
        await _stockRepository.UpdateAsync(stock);
    }
    public async Task TransferStockAsync(Guid productId, Guid fromWarehouseId, Guid toWarehouseId, decimal quantity)
    {
        await IssueStockAsync(productId, fromWarehouseId, quantity);
        var fromStock = await _stockRepository.GetByProductAndWarehouseAsync(productId, fromWarehouseId);
        await ReceiveStockAsync(productId, toWarehouseId, quantity, fromStock?.UnitCost ?? 0);
    }
    public async Task AdjustStockAsync(Guid productId, Guid warehouseId, decimal newQuantity, string reason)
    {
        var stock = await _stockRepository.GetByProductAndWarehouseAsync(productId, warehouseId);
        if (stock == null) throw new Exception("Stock not found.");
        stock.QuantityOnHand = newQuantity;
        await _stockRepository.UpdateAsync(stock);
    }
}
