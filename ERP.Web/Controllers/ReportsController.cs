using ERP.Application.Interfaces;
using ERP.Domain.Entities.Reporting;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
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
    public async Task<IActionResult> Create([FromBody] CreateReportRequest request)
    {
        var ownerId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(ownerId)) return Forbid();

        var report = new Report
        {
            Name = request.Name,
            Description = request.Description,
            Code = request.Code,
            Category = request.Category,
            Module = request.Module,
            QueryDefinition = request.QueryDefinition,
            ChartConfiguration = request.ChartConfiguration,
            FilterParameters = request.FilterParameters,
            IsPublic = false,
            OwnerId = ownerId,
            Status = ReportStatus.Draft
        };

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

public sealed record CreateReportRequest(
    string Name,
    string Description,
    string Code,
    ReportCategory Category,
    string Module,
    string QueryDefinition,
    string? ChartConfiguration,
    string? FilterParameters);
