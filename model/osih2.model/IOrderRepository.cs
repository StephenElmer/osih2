namespace osih2.model;

/// <summary>
/// Repository interface for accessing and querying orders from unified data store.
/// Provides methods to retrieve all orders or filter by various criteria.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Gets all orders from both systems in unified format.
    /// </summary>
    Task<IEnumerable<Order>> GetAllOrdersAsync();

    /// <summary>
    /// Gets a specific order by its ID from either system.
    /// </summary>
    /// <param name="orderId">The order ID to search for (e.g., "A-2024-1001" or "241115-5001")</param>
    /// <returns>The order if found, null otherwise</returns>
    Task<Order?> GetOrderByIdAsync(string orderId);

    /// <summary>
    /// Gets all orders with a specific normalized status.
    /// </summary>
    /// <param name="status">The normalized status value (e.g., "Processing", "Completed")</param>
    /// <returns>Collection of orders matching the status</returns>
    Task<IEnumerable<Order>> GetOrdersByStatusAsync(string status);

    /// <summary>
    /// Gets all orders within a date range (inclusive).
    /// </summary>
    /// <param name="startDate">Start date in ISO format (YYYY-MM-DD)</param>
    /// <param name="endDate">End date in ISO format (YYYY-MM-DD)</param>
    /// <returns>Collection of orders within the date range</returns>
    Task<IEnumerable<Order>> GetOrdersByDateRangeAsync(string startDate, string endDate);

    /// <summary>
    /// Gets orders filtered by status and/or date range (all parameters optional).
    /// </summary>
    /// <param name="status">Normalized status value (optional)</param>
    /// <param name="startDate">Start date in ISO format (optional)</param>
    /// <param name="endDate">End date in ISO format (optional)</param>
    /// <returns>Collection of orders matching the criteria</returns>
    Task<IEnumerable<Order>> GetOrdersByStatusAndDateRangeAsync(string? status, string? startDate, string? endDate);
}
