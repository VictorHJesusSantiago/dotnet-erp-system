using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
public class TaxesController : ControllerBase
{
    private readonly ITaxService _taxService;
    public TaxesController(ITaxService taxService) => _taxService = taxService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _taxService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var tax = await _taxService.GetByIdAsync(id);
        if (tax == null) return NotFound();
        return Ok(tax);
    }
}
