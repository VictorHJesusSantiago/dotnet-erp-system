using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    public ProjectsController(IProjectService projectService) => _projectService = projectService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _projectService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var project = await _projectService.GetByIdAsync(id);
        if (project == null) return NotFound();
        return Ok(project);
    }
    [HttpGet("active")]
    public async Task<IActionResult> GetActive() => Ok(await _projectService.GetActiveProjectsAsync());
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectCommand command)
    {
        var project = new Domain.Entities.ProjectManagement.Project
        {
            Code = command.Code, Name = command.Name, Description = command.Description,
            CustomerId = command.CustomerId, StartDate = command.StartDate, EndDate = command.EndDate,
            Budget = command.Budget, EstimatedHours = command.EstimatedHours, Priority = command.Priority,
            ProjectManagerId = command.ProjectManagerId, Currency = command.Currency,
            Status = Domain.Entities.ProjectManagement.ProjectStatus.Planning
        };
        var result = await _projectService.CreateAsync(project);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateProjectCommand command)
    {
        var project = await _projectService.GetByIdAsync(id);
        if (project == null) return NotFound();
        project.Name = command.Name;
        project.Description = command.Description;
        await _projectService.UpdateAsync(project);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id) { await _projectService.DeleteAsync(id); return NoContent(); }
}
