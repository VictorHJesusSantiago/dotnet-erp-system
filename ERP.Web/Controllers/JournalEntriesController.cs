using ERP.Application.DTOs.Finance;
using ERP.Application.Interfaces;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
public class JournalEntriesController : ControllerBase
{
    private readonly IJournalEntryService _journalEntryService;
    public JournalEntriesController(IJournalEntryService journalEntryService) => _journalEntryService = journalEntryService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _journalEntryService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var entry = await _journalEntryService.GetByIdAsync(id);
        if (entry == null) return NotFound();
        return Ok(entry);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJournalEntryCommand command)
    {
        var lines = command.Lines.Select(l => new Domain.Entities.Finance.JournalEntryLine
        {
            AccountId = l.AccountId, Description = l.Description, DebitAmount = l.DebitAmount, CreditAmount = l.CreditAmount, CostCenter = l.CostCenter
        }).ToList();
        var entry = new Domain.Entities.Finance.JournalEntry
        {
            EntryDate = command.EntryDate, Description = command.Description, Reference = command.Reference,
            Currency = command.Currency, Status = Domain.Entities.Finance.JournalEntryStatus.Draft, Lines = lines
        };
        var result = await _journalEntryService.CreateAsync(entry);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var approverId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(approverId)) return Forbid();
        await _journalEntryService.ApproveAsync(id, approverId);
        return NoContent();
    }
    [HttpPost("{id}/post")]
    public async Task<IActionResult> Post(Guid id)
    {
        await _journalEntryService.PostAsync(id);
        return NoContent();
    }
}
