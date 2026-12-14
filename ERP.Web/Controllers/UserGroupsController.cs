using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class UserGroupsController : ControllerBase
{
    private readonly IUserGroupService _userGroupService;
    public UserGroupsController(IUserGroupService userGroupService) => _userGroupService = userGroupService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _userGroupService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var group = await _userGroupService.GetByIdAsync(id);
        if (group == null) return NotFound();
        return Ok(group);
    }
}
