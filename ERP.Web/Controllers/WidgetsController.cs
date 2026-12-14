using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class WidgetsController : ControllerBase
{
    private readonly IWidgetService _widgetService;
    public WidgetsController(IWidgetService widgetService) => _widgetService = widgetService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _widgetService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var widget = await _widgetService.GetByIdAsync(id);
        if (widget == null) return NotFound();
        return Ok(widget);
    }
}
