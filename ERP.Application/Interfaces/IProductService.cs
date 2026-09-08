using ERP.Domain.Entities.Inventory;

namespace ERP.Application.Interfaces;

public interface IProductService
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
    Task<Product?> GetBySKUAsync(string sku);
    Task<IReadOnlyList<Product>> GetLowStockProductsAsync();
}
