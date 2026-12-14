using ERP.Application.DTOs.Finance;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "FinanceAccess")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;
    public AccountsController(IAccountService accountService) => _accountService = accountService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _accountService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var account = await _accountService.GetByIdAsync(id);
        if (account == null) return NotFound();
        return Ok(account);
    }
    [HttpGet("chart")]
    public async Task<IActionResult> GetChartOfAccounts() => Ok(await _accountService.GetChartOfAccountsAsync());
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command)
    {
        var account = new Domain.Entities.Finance.Account
        {
            Code = command.Code, Name = command.Name, Description = command.Description,
            Type = command.Type, SubType = command.SubType, ParentAccountId = command.ParentAccountId,
            Currency = command.Currency, OpeningBalance = command.OpeningBalance, Balance = command.OpeningBalance
        };
        var result = await _accountService.CreateAsync(account);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateAccountCommand command)
    {
        var account = await _accountService.GetByIdAsync(id);
        if (account == null) return NotFound();
        account.Name = command.Name;
        account.Description = command.Description;
        await _accountService.UpdateAsync(account);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _accountService.DeleteAsync(id);
        return NoContent();
    }
}
