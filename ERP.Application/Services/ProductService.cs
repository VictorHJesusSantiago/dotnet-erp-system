using ERP.Application.Interfaces;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository) => _productRepository = productRepository;
    public async Task<Product?> GetByIdAsync(Guid id) => await _productRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Product>> GetAllAsync() => await _productRepository.GetAllAsync();
    public async Task<Product> CreateAsync(Product product) => await _productRepository.AddAsync(product);
    public async Task UpdateAsync(Product product) => await _productRepository.UpdateAsync(product);
    public async Task DeleteAsync(Guid id) => await _productRepository.DeleteAsync(id);
    public async Task<Product?> GetBySKUAsync(string sku) => await _productRepository.GetBySKUAsync(sku);
    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync() =>
        await _productRepository.GetLowStockProductsAsync();
}
