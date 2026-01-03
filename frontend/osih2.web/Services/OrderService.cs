using osih2.model;
using System.Text.Json;

namespace osih2.web.Services;

/// <summary>
/// Implementation of IOrderService that communicates with the Order API.
/// Uses IHttpClientFactory for resilient HTTP communication.
/// </summary>
public class OrderService : IOrderService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiBaseUrl;

    public OrderService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _apiBaseUrl = configuration?["ApiSettings:BaseUrl"] ?? "https://localhost:5001";
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/api/orders");
            
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error retrieving orders: {response.StatusCode}");
                return new List<Order>();
            }

            var content = await response.Content.ReadAsStringAsync();
            var orders = JsonSerializer.Deserialize<List<Order>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return orders ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in GetAllOrdersAsync: {ex.Message}");
            return new List<Order>();
        }
    }

    public async Task<Order?> GetOrderByIdAsync(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return null;

        try
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/api/orders/{Uri.EscapeDataString(orderId)}");
            
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error retrieving order {orderId}: {response.StatusCode}");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var order = JsonSerializer.Deserialize<Order>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return order;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in GetOrderByIdAsync: {ex.Message}");
            return null;
        }
    }

    public async Task<List<Order>> SearchOrdersAsync(string? status, string? startDate, string? endDate)
    {
        try
        {
            var queryParams = new List<string>();
            
            if (!string.IsNullOrWhiteSpace(status))
                queryParams.Add($"status={Uri.EscapeDataString(status)}");
            
            if (!string.IsNullOrWhiteSpace(startDate))
                queryParams.Add($"startDate={Uri.EscapeDataString(startDate)}");
            
            if (!string.IsNullOrWhiteSpace(endDate))
                queryParams.Add($"endDate={Uri.EscapeDataString(endDate)}");

            var url = $"{_apiBaseUrl}/api/orders/search";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            Console.WriteLine($"[SearchOrdersAsync] URL: {url}");
            Console.WriteLine($"[SearchOrdersAsync] Parameters - Status: {status}, StartDate: {startDate}, EndDate: {endDate}");

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(url);
            
            Console.WriteLine($"[SearchOrdersAsync] Response Status: {response.StatusCode}");
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[SearchOrdersAsync] Error response: {errorContent}");
                Console.WriteLine($"Error searching orders: {response.StatusCode}");
                return new List<Order>();
            }

            var content = await response.Content.ReadAsStringAsync();
            var orders = JsonSerializer.Deserialize<List<Order>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return orders ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in SearchOrdersAsync: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return new List<Order>();
        }
    }
}
