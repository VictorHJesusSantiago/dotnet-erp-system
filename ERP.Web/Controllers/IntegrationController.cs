using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class IntegrationController : ControllerBase
{
    private readonly IIntegrationService _integrationService;
    public IntegrationController(IIntegrationService integrationService) => _integrationService = integrationService;
    [HttpGet("systems")]
    public async Task<IActionResult> GetSystems() => Ok(await _integrationService.GetActiveSystemsAsync());
    [HttpGet("sync-logs/{systemId}")]
    public async Task<IActionResult> GetSyncLogs(Guid systemId) => Ok(await _integrationService.GetSyncLogsAsync(systemId));
}
