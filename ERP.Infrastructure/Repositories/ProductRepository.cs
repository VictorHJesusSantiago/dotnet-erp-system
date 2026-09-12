using ERP.Domain.Entities.Inventory;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Product?> GetBySKUAsync(string sku) =>
        await _dbSet.FirstOrDefaultAsync(p => p.SKU == sku);
    public async Task<Product?> GetByBarcodeAsync(string barcode) =>
        await _dbSet.FirstOrDefaultAsync(p => p.Barcode == barcode);
    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(string categoryId) =>
        await _dbSet.Where(p => p.CategoryId == categoryId).ToListAsync();
    public async Task<IReadOnlyList<Product>> GetActiveProductsAsync() =>
        await _dbSet.Where(p => p.Status == ProductStatus.Active).ToListAsync();
    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync() =>
        await _dbSet.Where(p => p.Stocks.Any(s => s.QuantityOnHand <= p.ReorderLevel)).ToListAsync();
}
