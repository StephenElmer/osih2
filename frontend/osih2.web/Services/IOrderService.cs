using osih2.model;

namespace osih2.web.Services;

/// <summary>
/// Service for communicating with the Order API.
/// Provides methods to retrieve and search orders.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Gets all orders from the API.
    /// </summary>
    Task<List<Order>> GetAllOrdersAsync();

    /// <summary>
    /// Gets a specific order by ID from the API.
    /// </summary>
    /// <param name="orderId">The order ID to retrieve</param>
    Task<Order?> GetOrderByIdAsync(string orderId);

    /// <summary>
    /// Searches and filters orders with optional status and date range criteria.
    /// </summary>
    /// <param name="status">Optional status filter</param>
    /// <param name="startDate">Optional start date in YYYY-MM-DD format</param>
    /// <param name="endDate">Optional end date in YYYY-MM-DD format</param>
    Task<List<Order>> SearchOrdersAsync(string? status, string? startDate, string? endDate);
}
