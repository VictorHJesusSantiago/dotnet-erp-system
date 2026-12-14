using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class BranchesController : ControllerBase
{
    private readonly IBranchService _branchService;
    public BranchesController(IBranchService branchService) => _branchService = branchService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _branchService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var branch = await _branchService.GetByIdAsync(id);
        if (branch == null) return NotFound();
        return Ok(branch);
    }
}
