using ERP.Application.DTOs.UserManagement;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    public RolesController(IRoleService roleService) => _roleService = roleService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _roleService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var role = await _roleService.GetByIdAsync(id);
        if (role == null) return NotFound();
        return Ok(role);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command)
    {
        var role = new Domain.Entities.UserManagement.Role
        {
            Name = command.Name,
            Description = command.Description,
            IsActive = true
        };
        var result = await _roleService.CreateAsync(role);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
