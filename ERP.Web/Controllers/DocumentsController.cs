using ERP.Application.Interfaces;
using ERP.Domain.Entities.DocumentManagement;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    public DocumentsController(IDocumentService documentService) => _documentService = documentService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _documentService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var doc = await _documentService.GetByIdAsync(id);
        if (doc == null) return NotFound();
        return Ok(doc);
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term) => Ok(await _documentService.SearchAsync(term));
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Document document)
    {
        var result = await _documentService.CreateAsync(document);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id) { await _documentService.ApproveAsync(id, "System"); return NoContent(); }
}
