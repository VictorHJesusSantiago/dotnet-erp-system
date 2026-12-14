using ERP.Application.Interfaces;
using ERP.Domain.Entities.SupplyChain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "InventoryAccess")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;
    public SuppliersController(ISupplierService supplierService) => _supplierService = supplierService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok((await _supplierService.GetAllAsync()).Select(ToResponse));
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);
        if (supplier == null) return NotFound();
        return Ok(ToResponse(supplier));
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SupplierRequest request)
    {
        var supplier = new Supplier
        {
            Code = request.Code,
            Name = request.Name,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            City = request.City,
            State = request.State,
            ZipCode = request.ZipCode,
            Country = request.Country,
            TaxId = request.TaxId,
            Website = request.Website,
            Status = request.Status,
            Currency = request.Currency,
            Notes = request.Notes
        };

        var result = await _supplierService.CreateAsync(supplier);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ToResponse(result));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SupplierRequest request)
    {
        var supplier = await _supplierService.GetByIdAsync(id);
        if (supplier == null) return NotFound();

        supplier.Code = request.Code;
        supplier.Name = request.Name;
        supplier.ContactPerson = request.ContactPerson;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;
        supplier.Address = request.Address;
        supplier.City = request.City;
        supplier.State = request.State;
        supplier.ZipCode = request.ZipCode;
        supplier.Country = request.Country;
        supplier.TaxId = request.TaxId;
        supplier.Website = request.Website;
        supplier.Status = request.Status;
        supplier.Currency = request.Currency;
        supplier.Notes = request.Notes;
        await _supplierService.UpdateAsync(supplier);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _supplierService.DeleteAsync(id);
        return NoContent();
    }

    private static SupplierResponse ToResponse(Supplier supplier) => new(
        supplier.Id,
        supplier.Code,
        supplier.Name,
        supplier.ContactPerson,
        supplier.Email,
        supplier.Phone,
        supplier.Address,
        supplier.City,
        supplier.State,
        supplier.ZipCode,
        supplier.Country,
        supplier.Website,
        supplier.Status,
        supplier.Currency,
        supplier.Notes);
}

public sealed record SupplierRequest(
    string Code,
    string Name,
    string ContactPerson,
    string Email,
    string Phone,
    string Address,
    string City,
    string State,
    string ZipCode,
    string Country,
    string TaxId,
    string Website,
    SupplierStatus Status,
    string Currency,
    string Notes);

public sealed record SupplierResponse(
    Guid Id,
    string Code,
    string Name,
    string ContactPerson,
    string Email,
    string Phone,
    string Address,
    string City,
    string State,
    string ZipCode,
    string Country,
    string Website,
    SupplierStatus Status,
    string Currency,
    string Notes);
