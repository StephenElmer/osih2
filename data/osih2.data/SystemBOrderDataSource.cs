using osih2.model;

namespace osih2.data;

/// <summary>
/// Data source for System B orders.
/// Loads orders from a CSV file and converts them to the unified Order format.
/// System B uses US date format (MM/DD/YYYY) and numeric status codes (1-5).
/// CSV format: order_num, client_name, date_placed, total, order_status
/// </summary>
public class SystemBOrderDataSource : IOrderDataSource
{
    private readonly string _dataFilePath;

    public SystemBOrderDataSource(string fileName = "system_b_orders.csv")
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be empty", nameof(fileName));

        // Try multiple paths to find the file
        var possiblePaths = new List<string>();

        // Path 1: Assembly location directory
        var assemblyLocation = typeof(SystemBOrderDataSource).Assembly.Location;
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
                Console.WriteLine($"[SystemB] ERROR: Data file not found at {_dataFilePath}");
                return Enumerable.Empty<Order>();
            }

            Console.WriteLine($"[SystemB] Loading from: {_dataFilePath}");
            var orders = new List<Order>();
            var lines = await File.ReadAllLinesAsync(_dataFilePath);

            // Skip header line
            for (int i = 1; i < lines.Length; i++)
            {
                var order = ParseCsvLine(lines[i]);
                if (order != null)
                    orders.Add(order);
            }

            Console.WriteLine($"[SystemB] Loaded {orders.Count} orders");
            return orders;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SystemB] ERROR: {ex.Message}");
            return Enumerable.Empty<Order>();
        }
    }

    private Order? ParseCsvLine(string line)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            var fields = line.Split(',');

            if (fields.Length < 5)
                return null;

            var orderId = fields[0].Trim();
            var customer = fields[1].Trim();
            var orderDate = fields[2].Trim();
            var amountStr = fields[3].Trim();
            var statusStr = fields[4].Trim();

            if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(customer) ||
                string.IsNullOrEmpty(orderDate) || string.IsNullOrEmpty(statusStr))
            {
                return null;
            }

            // Convert US date format to ISO
            var isoDate = DateHelper.ConvertUsDateToIso(orderDate);

            // Parse numeric status code
            if (!int.TryParse(statusStr, out var statusCode))
            {
                return null;
            }

            var normalizedStatus = OrderStatusExtensions.FromSystemBCode(statusCode).ToString();

            // Parse amount
            if (!decimal.TryParse(amountStr, out var amount))
            {
                return null;
            }

            return new Order(
                OrderId: orderId,
                SourceSystem: "SystemB",
                CustomerName: customer,
                OrderDate: isoDate,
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
