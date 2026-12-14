using ERP.Application.DTOs.Inventory;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "InventoryAccess")]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;
    public WarehousesController(IWarehouseService warehouseService) => _warehouseService = warehouseService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _warehouseService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var warehouse = await _warehouseService.GetByIdAsync(id);
        if (warehouse == null) return NotFound();
        return Ok(warehouse);
    }
}
