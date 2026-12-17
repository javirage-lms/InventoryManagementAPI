using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovementController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public MovementController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// Register an entry or exit of inventory and update the product stock.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(InventoryMovementResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InventoryMovementResponse>> Register(
        [FromBody] RegisterMovementRequest request,
        CancellationToken cancellationToken)
    {
        var movement = await _inventoryService.RegisterMovementAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetHistoryByProduct),
            new { productId = movement.ProductId },
            movement);
    }

    /// <summary>
    /// Get history of inventory movements for a specific product.
    /// </summary>
    [HttpGet("product/{productId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<InventoryMovementResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<InventoryMovementResponse>>> GetHistoryByProduct(
        int productId,
        CancellationToken cancellationToken)
    {
        var history = await _inventoryService.GetMovementHistoryAsync(productId, cancellationToken);
        return Ok(history);
    }
}
