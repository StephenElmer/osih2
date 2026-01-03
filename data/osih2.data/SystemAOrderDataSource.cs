using System.Text.Json;
using osih2.model;

namespace osih2.data;

/// <summary>
/// Data source for System A orders.
/// Loads orders from a JSON file and converts them to the unified Order format.
/// System A uses ISO date format (YYYY-MM-DD) and string status codes (PEND, PROC, SHIP, COMP, CANC).
/// </summary>
public class SystemAOrderDataSource : IOrderDataSource
{
    private readonly string _dataFilePath;

    public SystemAOrderDataSource(string fileName = "system_a_orders.json")
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be empty", nameof(fileName));

        // Try multiple paths to find the file
        var possiblePaths = new List<string>();

        // Path 1: Assembly location directory
        var assemblyLocation = typeof(SystemAOrderDataSource).Assembly.Location;
        var assemblyDirectory = Path.GetDirectoryName(assemblyLocation);
        if (!string.IsNullOrEmpty(assemblyDirectory))
        {
            possiblePaths.Add(Path.Combine(assemblyDirectory, fileName));
        }

        // Path 2: Current working directory
        possiblePaths.Add(Path.Combine(Directory.GetCurrentDirectory(), fileName));

        // Path 3: AppContext.BaseDirectory
        possiblePaths.Add(Path.Combine(AppContext.BaseDirectory, fileName));

        // Find the first path that exists
        _dataFilePath = possiblePaths.FirstOrDefault(p => File.Exists(p)) ?? possiblePaths[0];
    }

    public async Task<IEnumerable<Order>> GetOrdersAsync()
    {
        try
        {
            if (!File.Exists(_dataFilePath))
            {
                Console.WriteLine($"[SystemA] ERROR: Data file not found at {_dataFilePath}");
                return Enumerable.Empty<Order>();
            }

            Console.WriteLine($"[SystemA] Loading from: {_dataFilePath}");
            var json = await File.ReadAllTextAsync(_dataFilePath);
            var orders = new List<Order>();

            using (var document = JsonDocument.Parse(json))
            {
                var root = document.RootElement;

                // Handle both array and single object
                if (root.ValueKind == JsonValueKind.Array)
                {
                    foreach (var element in root.EnumerateArray())
                    {
                        var order = ParseOrderElement(element);
                        if (order != null)
                            orders.Add(order);
                    }
                }
                else if (root.ValueKind == JsonValueKind.Object)
                {
                    var order = ParseOrderElement(root);
                    if (order != null)
                        orders.Add(order);
                }
            }

            Console.WriteLine($"[SystemA] Loaded {orders.Count} orders");
            return orders;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SystemA] ERROR: {ex.Message}");
            return Enumerable.Empty<Order>();
        }
    }

    private Order? ParseOrderElement(JsonElement element)
    {
        try
        {
            if (!element.TryGetProperty("orderID", out var orderIdEl) ||
                !element.TryGetProperty("customer", out var customerEl) ||
                !element.TryGetProperty("orderDate", out var dateEl) ||
                !element.TryGetProperty("totalAmount", out var amountEl) ||
                !element.TryGetProperty("status", out var statusEl))
            {
                return null;
            }

            var orderId = orderIdEl.GetString();
            var customer = customerEl.GetString();
            var orderDate = dateEl.GetString();
            var statusCode = statusEl.GetString();

            if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(customer) ||
                string.IsNullOrEmpty(orderDate) || string.IsNullOrEmpty(statusCode))
            {
                return null;
            }

            if (!DateHelper.IsValidIsoDate(orderDate))
            {
                return null;
            }

            var normalizedStatus = OrderStatusExtensions.FromSystemACode(statusCode).ToString();
            var amount = amountEl.GetDecimal();

            return new Order(
                OrderId: orderId,
                SourceSystem: "SystemA",
                CustomerName: customer,
                OrderDate: orderDate,
                TotalAmount: amount,
                Status: normalizedStatus
            );
        }
        catch
        {
            return null;
        }
    }
}
