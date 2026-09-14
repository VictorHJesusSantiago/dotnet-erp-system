using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;
    public CompanyController(ICompanyService companyService) => _companyService = companyService;
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var company = await _companyService.GetCompanyAsync();
        if (company == null) return NotFound();
        return Ok(company);
    }
}
