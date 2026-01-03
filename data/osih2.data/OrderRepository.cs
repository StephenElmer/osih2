using osih2.model;

namespace osih2.data;

/// <summary>
/// Repository for managing orders from multiple data sources.
/// Loads orders from System A and System B lazily on first access or on explicit call.
/// All filtering and search operations work on the combined dataset.
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();
    private readonly IEnumerable<IOrderDataSource> _dataSources;
    private bool _initialized = false;
    private readonly object _initLock = new object();

    public OrderRepository(IEnumerable<IOrderDataSource> dataSources)
    {
        _dataSources = dataSources ?? throw new ArgumentNullException(nameof(dataSources));
    }

    /// <summary>
    /// Initializes the repository by loading orders from all data sources.
    /// Can be called explicitly or will initialize lazily on first access.
    /// </summary>
    public async Task InitializeAsync()
    {
        await EnsureInitializedAsync();
    }

    /// <summary>
    /// Initializes the repository by loading orders from all data sources.
    /// Uses lazy initialization - only loads once on first access.
    /// </summary>
    private async Task EnsureInitializedAsync()
    {
        if (_initialized)
            return;

        lock (_initLock)
        {
            if (_initialized)
                return;

            // Run initialization synchronously to avoid threading issues
            InitializeSync();
            _initialized = true;
        }
    }

    private void InitializeSync()
    {
        _orders.Clear();

        foreach (var source in _dataSources)
        {
            try
            {
                var task = source.GetOrdersAsync();
                task.Wait(5000); // Wait up to 5 seconds per source
                var orders = task.Result;
                _orders.AddRange(orders);
            }
            catch (Exception ex)
            {
                // Silently continue if a source fails
            }
        }
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        await EnsureInitializedAsync();
        return _orders.AsEnumerable();
    }

    public async Task<Order?> GetOrderByIdAsync(string orderId)
    {
        await EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(orderId))
            return null;

        var order = _orders.FirstOrDefault(o => o.OrderId.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        return order;
    }

    public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(string status)
    {
        await EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(status))
            return _orders.AsEnumerable();

        var filtered = _orders.Where(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        return filtered.AsEnumerable();
    }

    public async Task<IEnumerable<Order>> GetOrdersByDateRangeAsync(string startDate, string endDate)
    {
        await EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(startDate) || string.IsNullOrWhiteSpace(endDate))
            return _orders.AsEnumerable();

        // Validate dates
        if (!DateHelper.IsValidIsoDate(startDate) || !DateHelper.IsValidIsoDate(endDate))
            return Enumerable.Empty<Order>();

        // Filter inclusive of both dates
        var filtered = _orders.Where(o =>
            string.Compare(o.OrderDate, startDate, StringComparison.Ordinal) >= 0 &&
            string.Compare(o.OrderDate, endDate, StringComparison.Ordinal) <= 0
        );

        return filtered.AsEnumerable();
    }

    public async Task<IEnumerable<Order>> GetOrdersByStatusAndDateRangeAsync(string? status, string? startDate, string? endDate)
    {
        await EnsureInitializedAsync();

        var results = _orders.AsEnumerable();

        // Apply status filter if provided
        if (!string.IsNullOrWhiteSpace(status))
        {
            results = results.Where(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        // Apply date range filter if provided
        if (!string.IsNullOrWhiteSpace(startDate) || !string.IsNullOrWhiteSpace(endDate))
        {
            // Both dates must be provided for date range filtering
            if (!string.IsNullOrWhiteSpace(startDate) && !string.IsNullOrWhiteSpace(endDate))
            {
                if (DateHelper.IsValidIsoDate(startDate) && DateHelper.IsValidIsoDate(endDate))
                {
                    results = results.Where(o =>
                        string.Compare(o.OrderDate, startDate, StringComparison.Ordinal) >= 0 &&
                        string.Compare(o.OrderDate, endDate, StringComparison.Ordinal) <= 0
                    );
                }
                else
                {
                    return Enumerable.Empty<Order>();
                }
            }
        }

        return results.AsEnumerable();
    }
}
