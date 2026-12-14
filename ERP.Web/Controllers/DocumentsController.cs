using ERP.Application.Interfaces;
using ERP.Domain.Entities.DocumentManagement;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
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
    public async Task<IActionResult> Create([FromBody] CreateDocumentRequest request)
    {
        var ownerId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(ownerId)) return Forbid();

        var document = new Document
        {
            Title = request.Title,
            Description = request.Description,
            DocumentTypeId = request.DocumentTypeId,
            FileName = request.FileName,
            FilePath = request.FilePath,
            ContentType = request.ContentType,
            FileSize = request.FileSize,
            Version = request.Version,
            Status = DocumentStatus.Draft,
            OwnerId = ownerId,
            Department = request.Department,
            Tags = request.Tags,
            IsConfidential = request.IsConfidential,
            ExpiryDate = request.ExpiryDate,
            FolderId = request.FolderId
        };

        var result = await _documentService.CreateAsync(document);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var approverId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(approverId)) return Forbid();
        await _documentService.ApproveAsync(id, approverId);
        return NoContent();
    }
}

public sealed record CreateDocumentRequest(
    string Title,
    string Description,
    Guid DocumentTypeId,
    string FileName,
    string FilePath,
    string ContentType,
    long FileSize,
    string Version,
    string? Department,
    string Tags,
    bool IsConfidential,
    DateTime? ExpiryDate,
    Guid? FolderId);
