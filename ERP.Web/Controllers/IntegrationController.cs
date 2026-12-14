using ERP.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class IntegrationController : ControllerBase
{
    private readonly IExternalSystemRepository _externalSystemRepository;
    private readonly ISyncLogRepository _syncLogRepository;

    public IntegrationController(IExternalSystemRepository externalSystemRepository, ISyncLogRepository syncLogRepository)
    {
        _externalSystemRepository = externalSystemRepository;
        _syncLogRepository = syncLogRepository;
    }

    [HttpGet("systems")]
    public async Task<IActionResult> GetSystems()
    {
        var systems = await _externalSystemRepository.GetActiveSystemsAsync();
        return Ok(systems.Select(system => new
        {
            system.Id,
            system.Name,
            system.Description,
            system.Type,
            system.Status,
            system.IsActive,
            system.SyncIntervalMinutes,
            system.LastSyncDate
        }));
    }

    [HttpGet("sync-logs/{systemId:guid}")]
    public async Task<IActionResult> GetSyncLogs(Guid systemId)
    {
        var logs = await _syncLogRepository.GetByExternalSystemAsync(systemId);
        return Ok(logs.Select(log => new
        {
            log.Id,
            log.ExternalSystemId,
            log.EntityType,
            log.Direction,
            log.Status,
            log.StartTime,
            log.EndTime,
            log.RecordsProcessed,
            log.RecordsSucceeded,
            log.RecordsFailed,
            log.CorrelationId
        }));
    }
}
