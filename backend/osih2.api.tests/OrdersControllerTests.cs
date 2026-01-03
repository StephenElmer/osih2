using Xunit;
using Moq;
using osih2.model;
using osih2.api.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace osih2.api.tests;

public class OrdersControllerTests
{
    private readonly Mock<IOrderRepository> _mockRepository;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _mockRepository = new Mock<IOrderRepository>();
        _controller = new OrdersController(_mockRepository.Object);
    }

    [Fact]
    public async Task GetAll_WithOrders_Returns200WithOrderList()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("B-1", "SystemB", "Customer2", "2024-11-16", 200m, "Pending")
        };
        _mockRepository.Setup(r => r.GetAllOrdersAsync()).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedOrders = Assert.IsAssignableFrom<IEnumerable<Order>>(okResult.Value);
        Assert.Equal(2, returnedOrders.Count());
    }

    [Fact]
    public async Task GetAll_WithException_Returns500()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAllOrdersAsync()).ThrowsAsync(new Exception("Test error"));

        // Act
        var result = await _controller.GetAll();

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
    }

    [Fact]
    public async Task GetById_WithValidId_Returns200WithOrder()
    {
        // Arrange
        var order = new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing");
        _mockRepository.Setup(r => r.GetOrderByIdAsync("A-1")).ReturnsAsync(order);

        // Act
        var result = await _controller.GetById("A-1");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedOrder = Assert.IsType<Order>(okResult.Value);
        Assert.Equal("A-1", returnedOrder.OrderId);
    }

    [Fact]
    public async Task GetById_WithNonExistentId_Returns404()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetOrderByIdAsync("INVALID")).ReturnsAsync((Order?)null);

        // Act
        var result = await _controller.GetById("INVALID");

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(404, notFoundResult.StatusCode);
    }

    [Fact]
    public async Task GetById_WithEmptyId_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.GetById("");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithStatusFilter_Returns200WithFiltered()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };
        _mockRepository.Setup(r => r.GetOrdersByStatusAndDateRangeAsync("Processing", null, null))
            .ReturnsAsync(orders);

        // Act
        var result = await _controller.Search("Processing", null, null);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithDateRange_Returns200WithFiltered()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };
        _mockRepository.Setup(r => r.GetOrdersByStatusAndDateRangeAsync(null, "2024-11-15", "2024-11-20"))
            .ReturnsAsync(orders);

        // Act
        var result = await _controller.Search(null, "2024-11-15", "2024-11-20");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithBothFilters_Returns200WithFiltered()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };
        _mockRepository.Setup(r => r.GetOrdersByStatusAndDateRangeAsync("Processing", "2024-11-15", "2024-11-20"))
            .ReturnsAsync(orders);

        // Act
        var result = await _controller.Search("Processing", "2024-11-15", "2024-11-20");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithInvalidStartDate_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.Search(null, "invalid", "2024-11-20");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithInvalidEndDate_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.Search(null, "2024-11-15", "invalid");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithStartDateAfterEndDate_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.Search(null, "2024-11-20", "2024-11-15");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    [Fact]
    public async Task Search_WithException_Returns500()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetOrdersByStatusAndDateRangeAsync(null, null, null))
            .ThrowsAsync(new Exception("Test error"));

        // Act
        var result = await _controller.Search(null, null, null);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
    }
}
