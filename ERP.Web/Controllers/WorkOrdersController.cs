using ERP.Application.DTOs.Manufacturing;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "InventoryAccess")]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderService _workOrderService;
    public WorkOrdersController(IWorkOrderService workOrderService) => _workOrderService = workOrderService;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _workOrderService.GetAllAsync());
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var wo = await _workOrderService.GetByIdAsync(id);
        if (wo == null) return NotFound();
        return Ok(wo);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkOrderCommand command)
    {
        var wo = new Domain.Entities.Manufacturing.WorkOrder
        {
            ProductCode = command.ProductCode, ProductName = command.ProductName,
            PlannedQuantity = command.PlannedQuantity, PlannedStartDate = command.PlannedStartDate,
            PlannedEndDate = command.PlannedEndDate, BOMId = command.BOMId,
            WorkCenterId = command.WorkCenterId, Priority = command.Priority,
            AssignedTo = command.AssignedTo, Notes = command.Notes,
            Status = Domain.Entities.Manufacturing.WorkOrderStatus.Draft
        };
        var result = await _workOrderService.CreateAsync(wo);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/start")]
    public async Task<IActionResult> Start(Guid id) { await _workOrderService.StartAsync(id); return NoContent(); }
    [HttpPost("{id}/complete")]
    public async Task<IActionResult> Complete(Guid id) { await _workOrderService.CompleteAsync(id); return NoContent(); }
}
