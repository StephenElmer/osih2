using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using osih2.model;
using osih2.web.Services;

namespace osih2.web.Pages;

public class IndexModel : PageModel
{
    private readonly IOrderService _orderService;

    public List<Order> AllOrders { get; set; } = new();
    public List<Order> DisplayOrders { get; set; } = new();
    public Order? SelectedOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterStatus { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterStartDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterEndDate { get; set; }

    public IndexModel(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    public async Task OnGetAsync()
    {
        AllOrders = await _orderService.GetAllOrdersAsync();
        
        // Apply filters
        if (!string.IsNullOrWhiteSpace(FilterStatus) || !string.IsNullOrWhiteSpace(FilterStartDate) || !string.IsNullOrWhiteSpace(FilterEndDate))
        {
            DisplayOrders = await _orderService.SearchOrdersAsync(FilterStatus, FilterStartDate, FilterEndDate);
        }
        else
        {
            DisplayOrders = AllOrders;
        }
    }

    public async Task<IActionResult> OnGetSelectOrderAsync(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return BadRequest(new { error = "Order ID required" });

        var order = await _orderService.GetOrderByIdAsync(orderId);
        if (order == null)
            return NotFound(new { error = "Order not found" });

        return new JsonResult(order);
    }
}
