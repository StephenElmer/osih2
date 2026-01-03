using Microsoft.AspNetCore.Mvc;
using osih2.data;
using osih2.model;

namespace osih2.api.Controllers;

/// <summary>
/// API endpoints for managing and querying orders from both System A and System B.
/// All orders are returned in a unified format with normalized dates (ISO 8601) and status values.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _repository;

    public OrdersController(IOrderRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Gets all orders from both System A and System B in unified format.
    /// </summary>
    /// <returns>Array of all orders</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
    {
        try
        {
            var orders = await _repository.GetAllOrdersAsync();
            return Ok(orders);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetAll: {ex.Message}");
            return StatusCode(500, new { error = "Failed to retrieve orders", details = ex.Message });
        }
    }

    /// <summary>
    /// Gets a specific order by its ID from either system.
    /// </summary>
    /// <param name="orderId">The order ID to retrieve (e.g., "A-2024-1001" or "241115-5001")</param>
    /// <returns>The requested order if found</returns>
    [HttpGet("{orderId}")]
    public async Task<ActionResult<Order>> GetById([FromRoute] string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return BadRequest(new { error = "Order ID cannot be empty" });

        try
        {
            var order = await _repository.GetOrderByIdAsync(orderId);
            if (order == null)
                return NotFound(new { error = $"Order '{orderId}' not found" });

            return Ok(order);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetById({orderId}): {ex.Message}");
            return StatusCode(500, new { error = "Failed to retrieve order", details = ex.Message });
        }
    }

    /// <summary>
    /// Searches and filters orders by status and/or date range.
    /// At least one filter parameter should be provided for meaningful results.
    /// </summary>
    /// <param name="status">Normalized order status to filter by (optional). Valid values: Pending, Processing, Shipped, Completed, Cancelled</param>
    /// <param name="startDate">Start date for date range filter in ISO format YYYY-MM-DD (optional)</param>
    /// <param name="endDate">End date for date range filter in ISO format YYYY-MM-DD (optional)</param>
    /// <returns>Array of orders matching the filter criteria</returns>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Order>>> Search(
        [FromQuery] string? status,
        [FromQuery] string? startDate,
        [FromQuery] string? endDate)
    {
        try
        {
            // Validate date parameters if provided
            if (!string.IsNullOrWhiteSpace(startDate) && !DateHelper.IsValidIsoDate(startDate))
                return BadRequest(new { error = "Invalid startDate format. Use YYYY-MM-DD" });

            if (!string.IsNullOrWhiteSpace(endDate) && !DateHelper.IsValidIsoDate(endDate))
                return BadRequest(new { error = "Invalid endDate format. Use YYYY-MM-DD" });

            // Validate date range
            if (!string.IsNullOrWhiteSpace(startDate) && !string.IsNullOrWhiteSpace(endDate))
            {
                var comparison = DateHelper.CompareIsoDates(startDate, endDate);
                if (comparison > 0)
                    return BadRequest(new { error = "startDate cannot be after endDate" });
            }

            var orders = await _repository.GetOrdersByStatusAndDateRangeAsync(status, startDate, endDate);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Search: {ex.Message}");
            return StatusCode(500, new { error = "Search failed", details = ex.Message });
        }
    }
}
