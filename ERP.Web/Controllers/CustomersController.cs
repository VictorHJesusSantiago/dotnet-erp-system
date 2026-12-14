using ERP.Application.Interfaces;
using ERP.Domain.Entities.Sales;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "SalesAccess")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    public CustomersController(ICustomerService customerService) => _customerService = customerService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok((await _customerService.GetAllAsync()).Select(ToResponse));
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer == null) return NotFound();
        return Ok(ToResponse(customer));
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string name) =>
        Ok((await _customerService.SearchByNameAsync(name)).Select(ToResponse));
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerRequest request)
    {
        var ownerId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(ownerId)) return Forbid();

        var customer = new Customer
        {
            Code = request.Code,
            Name = request.Name,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Website = request.Website,
            Type = request.Type,
            Status = CustomerStatus.Active,
            BillingAddress = request.BillingAddress,
            BillingCity = request.BillingCity,
            BillingState = request.BillingState,
            BillingZipCode = request.BillingZipCode,
            BillingCountry = request.BillingCountry,
            ShippingAddress = request.ShippingAddress,
            ShippingCity = request.ShippingCity,
            ShippingState = request.ShippingState,
            ShippingZipCode = request.ShippingZipCode,
            ShippingCountry = request.ShippingCountry,
            TaxId = request.TaxId,
            Currency = request.Currency,
            PriceLevel = request.PriceLevel,
            SalesRepId = ownerId,
            Notes = request.Notes
        };

        var result = await _customerService.CreateAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ToResponse(result));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CustomerRequest request)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer == null) return NotFound();

        customer.Code = request.Code;
        customer.Name = request.Name;
        customer.ContactPerson = request.ContactPerson;
        customer.Email = request.Email;
        customer.Phone = request.Phone;
        customer.Website = request.Website;
        customer.Type = request.Type;
        customer.BillingAddress = request.BillingAddress;
        customer.BillingCity = request.BillingCity;
        customer.BillingState = request.BillingState;
        customer.BillingZipCode = request.BillingZipCode;
        customer.BillingCountry = request.BillingCountry;
        customer.ShippingAddress = request.ShippingAddress;
        customer.ShippingCity = request.ShippingCity;
        customer.ShippingState = request.ShippingState;
        customer.ShippingZipCode = request.ShippingZipCode;
        customer.ShippingCountry = request.ShippingCountry;
        customer.TaxId = request.TaxId;
        customer.Currency = request.Currency;
        customer.PriceLevel = request.PriceLevel;
        customer.Notes = request.Notes;
        await _customerService.UpdateAsync(customer);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _customerService.DeleteAsync(id);
        return NoContent();
    }

    private static CustomerResponse ToResponse(Customer customer) => new(
        customer.Id,
        customer.Code,
        customer.Name,
        customer.ContactPerson,
        customer.Email,
        customer.Phone,
        customer.Website,
        customer.Type,
        customer.Status,
        customer.BillingAddress,
        customer.BillingCity,
        customer.BillingState,
        customer.BillingZipCode,
        customer.BillingCountry,
        customer.ShippingAddress,
        customer.ShippingCity,
        customer.ShippingState,
        customer.ShippingZipCode,
        customer.ShippingCountry,
        customer.Currency,
        customer.PriceLevel,
        customer.Notes);
}

public sealed record CustomerRequest(
    string Code,
    string Name,
    string ContactPerson,
    string Email,
    string Phone,
    string Website,
    CustomerType Type,
    string BillingAddress,
    string BillingCity,
    string BillingState,
    string BillingZipCode,
    string BillingCountry,
    string ShippingAddress,
    string ShippingCity,
    string ShippingState,
    string ShippingZipCode,
    string ShippingCountry,
    string TaxId,
    string Currency,
    string PriceLevel,
    string Notes);

public sealed record CustomerResponse(
    Guid Id,
    string Code,
    string Name,
    string ContactPerson,
    string Email,
    string Phone,
    string Website,
    CustomerType Type,
    CustomerStatus Status,
    string BillingAddress,
    string BillingCity,
    string BillingState,
    string BillingZipCode,
    string BillingCountry,
    string ShippingAddress,
    string ShippingCity,
    string ShippingState,
    string ShippingZipCode,
    string ShippingCountry,
    string Currency,
    string PriceLevel,
    string Notes);
