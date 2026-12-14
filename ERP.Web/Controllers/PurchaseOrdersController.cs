using ERP.Application.DTOs.SupplyChain;
using ERP.Application.Interfaces;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "ManagerOrAbove")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _purchaseOrderService;
    public PurchaseOrdersController(IPurchaseOrderService purchaseOrderService) => _purchaseOrderService = purchaseOrderService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _purchaseOrderService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _purchaseOrderService.GetByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseOrderCommand command)
    {
        var items = command.Items.Select(i => new Domain.Entities.SupplyChain.PurchaseOrderItem
        {
            ProductCode = i.ProductCode, ProductName = i.ProductName, Description = i.Description,
            Unit = i.Unit, Quantity = i.Quantity, UnitPrice = i.UnitPrice, TaxPercentage = i.TaxPercentage,
            LineTotal = i.Quantity * i.UnitPrice
        }).ToList();
        var order = new Domain.Entities.SupplyChain.PurchaseOrder
        {
            SupplierId = command.SupplierId, OrderDate = command.OrderDate, ExpectedDeliveryDate = command.ExpectedDeliveryDate,
            ShippingAddress = command.ShippingAddress, PaymentTerms = command.PaymentTerms,
            DiscountAmount = command.DiscountAmount, ShippingCost = command.ShippingCost,
            Currency = command.Currency, Notes = command.Notes, Items = items
        };
        var result = await _purchaseOrderService.CreateAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var approverId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(approverId)) return Forbid();
        await _purchaseOrderService.ApproveAsync(id, approverId);
        return NoContent();
    }
}
