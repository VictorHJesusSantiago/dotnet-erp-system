using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class KPIsController : ControllerBase
{
    private readonly IKPIService _kpiService;
    public KPIsController(IKPIService kpiService) => _kpiService = kpiService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _kpiService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var kpi = await _kpiService.GetByIdAsync(id);
        if (kpi == null) return NotFound();
        return Ok(kpi);
    }
}
