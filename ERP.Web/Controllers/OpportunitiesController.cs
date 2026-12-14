using ERP.Application.DTOs.CRM;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "SalesAccess")]
public class OpportunitiesController : ControllerBase
{
    private readonly IOpportunityService _opportunityService;
    public OpportunitiesController(IOpportunityService opportunityService) => _opportunityService = opportunityService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _opportunityService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var opp = await _opportunityService.GetByIdAsync(id);
        if (opp == null) return NotFound();
        return Ok(opp);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOpportunityCommand command)
    {
        var opp = new Domain.Entities.CRM.Opportunity
        {
            Name = command.Name, CustomerId = command.CustomerId, ContactId = command.ContactId,
            Amount = command.Amount, Probability = command.Probability, ExpectedCloseDate = command.ExpectedCloseDate,
            AssignedTo = command.AssignedTo, Source = command.Source, Description = command.Description,
            Status = Domain.Entities.CRM.OpportunityStatus.Open
        };
        var result = await _opportunityService.CreateAsync(opp);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/win")]
    public async Task<IActionResult> Win(Guid id, [FromQuery] decimal revenue)
    {
        await _opportunityService.WinAsync(id, revenue);
        return NoContent();
    }
    [HttpPost("{id}/lose")]
    public async Task<IActionResult> Lose(Guid id, [FromQuery] string reason)
    {
        await _opportunityService.LoseAsync(id, reason);
        return NoContent();
    }
}
