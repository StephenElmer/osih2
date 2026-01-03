namespace osih2.model;

/// <summary>
/// Interface for data sources that provide orders from different systems.
/// Allows for extensible architecture where new systems can be added by implementing this interface.
/// </summary>
public interface IOrderDataSource
{
    /// <summary>
    /// Gets all orders from this data source in unified Order format.
    /// Each implementation handles parsing and normalization of its specific system format.
    /// </summary>
    /// <returns>Collection of orders from this source</returns>
    Task<IEnumerable<Order>> GetOrdersAsync();
}
