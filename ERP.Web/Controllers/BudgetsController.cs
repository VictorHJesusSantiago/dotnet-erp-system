using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;
    public BudgetsController(IBudgetService budgetService) => _budgetService = budgetService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _budgetService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var budget = await _budgetService.GetByIdAsync(id);
        if (budget == null) return NotFound();
        return Ok(budget);
    }
}
