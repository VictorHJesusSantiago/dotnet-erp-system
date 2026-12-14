using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
public class FiscalYearsController : ControllerBase
{
    private readonly IFiscalYearService _fiscalYearService;
    public FiscalYearsController(IFiscalYearService fiscalYearService) => _fiscalYearService = fiscalYearService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _fiscalYearService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var fy = await _fiscalYearService.GetByIdAsync(id);
        if (fy == null) return NotFound();
        return Ok(fy);
    }
}
