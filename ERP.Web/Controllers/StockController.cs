using ERP.Application.DTOs.Inventory;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "InventoryAccess")]
public class StockController : ControllerBase
{
    private readonly IStockService _stockService;
    public StockController(IStockService stockService) => _stockService = stockService;
    [HttpGet("warehouse/{warehouseId}")]
    public async Task<IActionResult> GetByWarehouse(Guid warehouseId) => Ok(await _stockService.GetByWarehouseAsync(warehouseId));
    [HttpPost("receive")]
    public async Task<IActionResult> Receive([FromBody] ReceiveStockCommand command)
    {
        await _stockService.ReceiveStockAsync(command.ProductId, command.WarehouseId, command.Quantity, command.UnitCost);
        return Ok();
    }
    [HttpPost("issue")]
    public async Task<IActionResult> Issue([FromBody] ReceiveStockCommand command)
    {
        await _stockService.IssueStockAsync(command.ProductId, command.WarehouseId, command.Quantity);
        return Ok();
    }
    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferStockCommand command)
    {
        await _stockService.TransferStockAsync(command.ProductId, command.FromWarehouseId, command.ToWarehouseId, command.Quantity);
        return Ok();
    }
}

public class TransferStockCommand
{
    public Guid ProductId { get; set; }
    public Guid FromWarehouseId { get; set; }
    public Guid ToWarehouseId { get; set; }
    public decimal Quantity { get; set; }
}
