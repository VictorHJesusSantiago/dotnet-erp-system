using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class DocumentTemplatesController : ControllerBase
{
    private readonly IDocumentTemplateService _templateService;
    public DocumentTemplatesController(IDocumentTemplateService templateService) => _templateService = templateService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _templateService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var template = await _templateService.GetByIdAsync(id);
        if (template == null) return NotFound();
        return Ok(template);
    }
}
