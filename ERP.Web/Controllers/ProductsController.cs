using ERP.Application.DTOs.Inventory;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "InventoryAccess")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductsController(IProductService productService) => _productService = productService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _productService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();
        return Ok(product);
    }
    [HttpGet("sku/{sku}")]
    public async Task<IActionResult> GetBySKU(string sku)
    {
        var product = await _productService.GetBySKUAsync(sku);
        if (product == null) return NotFound();
        return Ok(product);
    }
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock() => Ok(await _productService.GetLowStockProductsAsync());
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var product = new Domain.Entities.Inventory.Product
        {
            SKU = command.SKU, Name = command.Name, Description = command.Description, Barcode = command.Barcode,
            CategoryId = command.CategoryId, Unit = command.Unit, CostPrice = command.CostPrice,
            SellingPrice = command.SellingPrice, MinimumStock = command.MinimumStock,
            MaximumStock = command.MaximumStock, ReorderLevel = command.ReorderLevel,
            WarehouseId = command.WarehouseId, Status = Domain.Entities.Inventory.ProductStatus.Active
        };
        var result = await _productService.CreateAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _productService.DeleteAsync(id);
        return NoContent();
    }
}
