using ERP.Application.DTOs.Sales;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Extensions;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "SalesAccess")]
public class SalesOrdersController : ControllerBase
{
    private readonly ISalesOrderService _salesOrderService;
    public SalesOrdersController(ISalesOrderService salesOrderService) => _salesOrderService = salesOrderService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _salesOrderService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _salesOrderService.GetByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSalesOrderCommand command)
    {
        var salesRepresentativeId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(salesRepresentativeId)) return Forbid();

        var items = command.Items.Select(i => new Domain.Entities.Sales.SalesOrderItem
        {
            ProductCode = i.ProductCode, ProductName = i.ProductName, Description = i.Description,
            Unit = i.Unit, Quantity = i.Quantity, UnitPrice = i.UnitPrice,
            DiscountPercentage = i.DiscountPercentage, TaxPercentage = i.TaxPercentage,
            LineTotal = i.Quantity * i.UnitPrice
        }).ToList();
        var order = new Domain.Entities.Sales.SalesOrder
        {
            CustomerId = command.CustomerId, OrderDate = command.OrderDate, RequiredDate = command.RequiredDate,
            ShippingAddress = command.ShippingAddress, BillingAddress = command.BillingAddress,
            PaymentTerms = command.PaymentTerms, ShippingMethod = command.ShippingMethod,
            DiscountAmount = command.DiscountAmount, ShippingCost = command.ShippingCost,
            Currency = command.Currency, Notes = command.Notes, SalesRepresentative = salesRepresentativeId,
            Items = items
        };
        var result = await _salesOrderService.CreateAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var approverId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(approverId)) return Forbid();
        await _salesOrderService.ApproveAsync(id, approverId);
        return NoContent();
    }
    [HttpPost("{id}/ship")]
    public async Task<IActionResult> Ship(Guid id) { await _salesOrderService.ShipAsync(id); return NoContent(); }
    [HttpPost("{id}/complete")]
    public async Task<IActionResult> Complete(Guid id) { await _salesOrderService.CompleteAsync(id); return NoContent(); }
}
