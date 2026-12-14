using ERP.Application.DTOs.CRM;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "SalesAccess")]
public class LeadsController : ControllerBase
{
    private readonly ILeadService _leadService;
    public LeadsController(ILeadService leadService) => _leadService = leadService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _leadService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var lead = await _leadService.GetByIdAsync(id);
        if (lead == null) return NotFound();
        return Ok(lead);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLeadCommand command)
    {
        var lead = new Domain.Entities.CRM.Lead
        {
            FirstName = command.FirstName, LastName = command.LastName, Email = command.Email,
            Phone = command.Phone, Company = command.Company, JobTitle = command.JobTitle,
            Source = command.Source, AssignedTo = command.AssignedTo, Notes = command.Notes,
            Status = Domain.Entities.CRM.LeadStatus.New
        };
        var result = await _leadService.CreateAsync(lead);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/convert")]
    public async Task<IActionResult> Convert(Guid id, [FromQuery] Guid? customerId, [FromQuery] Guid? opportunityId)
    {
        await _leadService.ConvertAsync(id, customerId, opportunityId);
        return NoContent();
    }
}
