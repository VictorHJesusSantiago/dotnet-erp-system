using ERP.Application.Interfaces;
using ERP.Domain.Entities.Reporting;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    public ReportsController(IReportService reportService) => _reportService = reportService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _reportService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var report = await _reportService.GetByIdAsync(id);
        if (report == null) return NotFound();
        return Ok(report);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Report report)
    {
        var result = await _reportService.CreateAsync(report);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/generate")]
    public async Task<IActionResult> Generate(Guid id, [FromBody] Dictionary<string, string> parameters)
    {
        var result = await _reportService.GenerateReportAsync(id, parameters);
        return Ok(new { message = result });
    }
}
