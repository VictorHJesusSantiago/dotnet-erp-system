using ERP.Application.DTOs.CRM;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "SalesAccess")]
public class CampaignsController : ControllerBase
{
    private readonly ICampaignService _campaignService;
    public CampaignsController(ICampaignService campaignService) => _campaignService = campaignService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _campaignService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var campaign = await _campaignService.GetByIdAsync(id);
        if (campaign == null) return NotFound();
        return Ok(campaign);
    }
}
