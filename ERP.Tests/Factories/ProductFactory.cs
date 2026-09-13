using ERP.Domain.Entities.Inventory;

namespace ERP.Tests.Factories;

public static class ProductFactory
{
    public static Product CreateProduct(string sku = "SKU001", string name = "Test Product")
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            SKU = sku,
            Name = name,
            Description = "Test product description",
            CostPrice = 10.00m,
            SellingPrice = 20.00m,
            MinimumStock = 10,
            MaximumStock = 100,
            ReorderLevel = 20,
            Status = ProductStatus.Active
        };
    }
    public static List<Product> CreateProducts(int count)
    {
        var products = new List<Product>();
        for (int i = 1; i <= count; i++)
            products.Add(CreateProduct($"SKU{i:D3}", $"Product{i}"));
        return products;
    }
}
