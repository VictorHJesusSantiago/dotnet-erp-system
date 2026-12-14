using ERP.Application.DTOs.Manufacturing;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "InventoryAccess")]
public class BOMsController : ControllerBase
{
    private readonly IBOMService _bomService;
    public BOMsController(IBOMService bomService) => _bomService = bomService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _bomService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var bom = await _bomService.GetByIdAsync(id);
        if (bom == null) return NotFound();
        return Ok(bom);
    }
}
