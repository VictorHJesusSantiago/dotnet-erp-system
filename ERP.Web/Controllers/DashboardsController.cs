using ERP.Application.Interfaces;
using ERP.Domain.Entities.Reporting;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class DashboardsController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    public DashboardsController(IDashboardService dashboardService) => _dashboardService = dashboardService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _dashboardService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var dashboard = await _dashboardService.GetByIdAsync(id);
        if (dashboard == null) return NotFound();
        return Ok(dashboard);
    }
    [HttpGet("default")]
    public async Task<IActionResult> GetDefault()
    {
        var dashboard = await _dashboardService.GetDefaultDashboardAsync();
        if (dashboard == null) return NotFound();
        return Ok(dashboard);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDashboardRequest request)
    {
        var ownerId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(ownerId)) return Forbid();

        var dashboard = new Dashboard
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = ownerId,
            IsDefault = false,
            IsPublic = false,
            LayoutColumns = request.LayoutColumns,
            Theme = request.Theme,
            Status = DashboardStatus.Draft,
            SortOrder = request.SortOrder
        };

        var result = await _dashboardService.CreateAsync(dashboard);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}

public sealed record CreateDashboardRequest(
    string Name,
    string Description,
    int LayoutColumns,
    string? Theme,
    int SortOrder);
