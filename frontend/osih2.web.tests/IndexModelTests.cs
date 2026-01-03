using Xunit;
using Moq;
using osih2.model;
using osih2.web.Pages;
using osih2.web.Services;

namespace osih2.web.tests;

public class IndexModelTests
{
    [Fact]
    public async Task OnGetAsync_LoadsAllOrders()
    {
        // Arrange
        var mockOrderService = new Mock<IOrderService>();
        var orders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new("B-1", "SystemB", "Customer2", "2024-11-16", 200m, "Pending")
        };
        mockOrderService.Setup(s => s.GetAllOrdersAsync()).ReturnsAsync(orders);

        var model = new IndexModel(mockOrderService.Object);

        // Act
        await model.OnGetAsync();

        // Assert
        Assert.Equal(2, model.AllOrders.Count);
        Assert.Equal(2, model.DisplayOrders.Count);
    }

    [Fact]
    public async Task OnGetAsync_WithStatusFilter_FiltersOrders()
    {
        // Arrange
        var mockOrderService = new Mock<IOrderService>();
        var allOrders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new("B-1", "SystemB", "Customer2", "2024-11-16", 200m, "Pending")
        };
        var filteredOrders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };

        mockOrderService.Setup(s => s.GetAllOrdersAsync()).ReturnsAsync(allOrders);
        mockOrderService.Setup(s => s.SearchOrdersAsync("Processing", null, null)).ReturnsAsync(filteredOrders);

        var model = new IndexModel(mockOrderService.Object);
        model.FilterStatus = "Processing";

        // Act
        await model.OnGetAsync();

        // Assert
        Assert.Equal(2, model.AllOrders.Count);
        Assert.Single(model.DisplayOrders);
        Assert.Equal("Processing", model.DisplayOrders[0].Status);
    }

    [Fact]
    public async Task OnGetAsync_WithDateRange_FiltersOrders()
    {
        // Arrange
        var mockOrderService = new Mock<IOrderService>();
        var allOrders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new("B-1", "SystemB", "Customer2", "2024-11-20", 200m, "Pending")
        };
        var filteredOrders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };

        mockOrderService.Setup(s => s.GetAllOrdersAsync()).ReturnsAsync(allOrders);
        mockOrderService.Setup(s => s.SearchOrdersAsync(null, "2024-11-15", "2024-11-18")).ReturnsAsync(filteredOrders);

        var model = new IndexModel(mockOrderService.Object);
        model.FilterStartDate = "2024-11-15";
        model.FilterEndDate = "2024-11-18";

        // Act
        await model.OnGetAsync();

        // Assert
        Assert.Equal(2, model.AllOrders.Count);
        Assert.Single(model.DisplayOrders);
    }

    [Fact]
    public async Task OnGetAsync_WithBothFilters_FiltersCombined()
    {
        // Arrange
        var mockOrderService = new Mock<IOrderService>();
        var allOrders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new("B-1", "SystemB", "Customer2", "2024-11-16", 200m, "Processing")
        };
        var filteredOrders = new List<Order>
        {
            new("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };

        mockOrderService.Setup(s => s.GetAllOrdersAsync()).ReturnsAsync(allOrders);
        mockOrderService.Setup(s => s.SearchOrdersAsync("Processing", "2024-11-15", "2024-11-15")).ReturnsAsync(filteredOrders);

        var model = new IndexModel(mockOrderService.Object);
        model.FilterStatus = "Processing";
        model.FilterStartDate = "2024-11-15";
        model.FilterEndDate = "2024-11-15";

        // Act
        await model.OnGetAsync();

        // Assert
        Assert.Equal(2, model.AllOrders.Count);
        Assert.Single(model.DisplayOrders);
    }
}
