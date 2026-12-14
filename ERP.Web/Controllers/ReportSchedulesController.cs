using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
public class ReportSchedulesController : ControllerBase
{
    private readonly IReportScheduleService _scheduleService;
    public ReportSchedulesController(IReportScheduleService scheduleService) => _scheduleService = scheduleService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _scheduleService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var schedule = await _scheduleService.GetByIdAsync(id);
        if (schedule == null) return NotFound();
        return Ok(schedule);
    }
}
