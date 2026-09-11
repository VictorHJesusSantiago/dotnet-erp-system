using ERP.Domain.Entities.Inventory;

namespace ERP.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetBySKUAsync(string sku);
    Task<Product?> GetByBarcodeAsync(string barcode);
    Task<IReadOnlyList<Product>> GetByCategoryAsync(string categoryId);
    Task<IReadOnlyList<Product>> GetActiveProductsAsync();
    Task<IReadOnlyList<Product>> GetLowStockProductsAsync();
}
