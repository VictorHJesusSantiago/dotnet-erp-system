using ERP.Application.Interfaces;
using ERP.Domain.Entities.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class SettingsController : ControllerBase
{
    private readonly ISettingsService _settingsService;
    public SettingsController(ISettingsService settingsService) => _settingsService = settingsService;
    [HttpGet("global")]
    public async Task<IActionResult> GetGlobalSettings([FromQuery] string category)
    {
        var settings = await _settingsService.GetGlobalSettingsByCategoryAsync(category);
        return Ok(settings);
    }
    [HttpGet("global/{key}")]
    public async Task<IActionResult> GetGlobalSetting(string key)
    {
        var setting = await _settingsService.GetGlobalSettingAsync(key);
        if (setting == null) return NotFound();
        return Ok(setting);
    }
    [HttpGet("module/{module}")]
    public async Task<IActionResult> GetModuleSettings(string module) => Ok(await _settingsService.GetModuleSettingsAsync(module));
}
