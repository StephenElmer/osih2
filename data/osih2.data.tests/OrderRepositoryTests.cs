using Xunit;
using Moq;
using osih2.model;

namespace osih2.data.tests;

public class OrderRepositoryTests
{
    private readonly Mock<IOrderDataSource> _mockDataSource1;
    private readonly Mock<IOrderDataSource> _mockDataSource2;
    private readonly OrderRepository _repository;

    public OrderRepositoryTests()
    {
        _mockDataSource1 = new Mock<IOrderDataSource>();
        _mockDataSource2 = new Mock<IOrderDataSource>();
        _repository = new OrderRepository(new[] { _mockDataSource1.Object, _mockDataSource2.Object });
    }

    [Fact]
    public async Task GetAllOrdersAsync_WithLoadedData_ReturnsAllOrders()
    {
        // Arrange
        var orders1 = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-16", 200m, "Pending")
        };
        var orders2 = new[]
        {
            new Order("B-1", "SystemB", "Customer3", "2024-11-17", 300m, "Shipped")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders1);
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders2);

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetAllOrdersAsync();

        // Assert
        Assert.Equal(3, result.Count());
        Assert.Contains(orders1[0], result);
        Assert.Contains(orders2[0], result);
    }

    [Fact]
    public async Task GetOrderByIdAsync_ExistingOrder_ReturnsOrder()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders);
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrderByIdAsync("A-1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("A-1", result.OrderId);
    }

    [Fact]
    public async Task GetOrderByIdAsync_NonExistingOrder_ReturnsNull()
    {
        // Arrange
        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrderByIdAsync("NONEXISTENT");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetOrdersByStatusAsync_FilterByStatus_ReturnsFilteredOrders()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-16", 200m, "Pending"),
            new Order("B-1", "SystemB", "Customer3", "2024-11-17", 300m, "Processing")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders.Take(2));
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders.Skip(2));

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByStatusAsync("Processing");

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, o => Assert.Equal("Processing", o.Status));
    }

    [Fact]
    public async Task GetOrdersByStatusAsync_CaseInsensitive_ReturnsMatchingOrders()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders);
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByStatusAsync("processing");

        // Assert
        Assert.Single(result);
        Assert.Equal("A-1", result.First().OrderId);
    }

    [Fact]
    public async Task GetOrdersByDateRangeAsync_WithinRange_ReturnsMatchingOrders()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-20", 200m, "Pending"),
            new Order("B-1", "SystemB", "Customer3", "2024-11-10", 300m, "Processing")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders.Take(2));
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders.Skip(2));

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByDateRangeAsync("2024-11-15", "2024-11-20");

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, o => 
            Assert.True(string.Compare(o.OrderDate, "2024-11-15") >= 0 &&
                        string.Compare(o.OrderDate, "2024-11-20") <= 0)
        );
    }

    [Fact]
    public async Task GetOrdersByStatusAndDateRangeAsync_WithBothFilters_ReturnsCombinedResults()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-16", 200m, "Processing"),
            new Order("B-1", "SystemB", "Customer3", "2024-11-17", 300m, "Pending")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders.Take(2));
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders.Skip(2));

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByStatusAndDateRangeAsync("Processing", "2024-11-15", "2024-11-16");

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, o => Assert.Equal("Processing", o.Status));
    }

    [Fact]
    public async Task GetOrdersByStatusAndDateRangeAsync_WithStatusOnly_FiltersCorrectly()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-16", 200m, "Pending")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders);
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByStatusAndDateRangeAsync("Processing", null, null);

        // Assert
        Assert.Single(result);
        Assert.Equal("Processing", result.First().Status);
    }

    [Fact]
    public async Task GetOrdersByStatusAndDateRangeAsync_WithDateRangeOnly_FiltersCorrectly()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-10", 200m, "Pending")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders);
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByStatusAndDateRangeAsync(null, "2024-11-15", "2024-11-20");

        // Assert
        Assert.Single(result);
        Assert.Equal("A-1", result.First().OrderId);
    }

    [Fact]
    public async Task GetOrdersByStatusAndDateRangeAsync_NoFilters_ReturnsAllOrders()
    {
        // Arrange
        var orders = new[]
        {
            new Order("A-1", "SystemA", "Customer1", "2024-11-15", 100m, "Processing"),
            new Order("A-2", "SystemA", "Customer2", "2024-11-16", 200m, "Pending")
        };

        _mockDataSource1.Setup(s => s.GetOrdersAsync()).ReturnsAsync(orders);
        _mockDataSource2.Setup(s => s.GetOrdersAsync()).ReturnsAsync(Enumerable.Empty<Order>());

        await _repository.InitializeAsync();

        // Act
        var result = await _repository.GetOrdersByStatusAndDateRangeAsync(null, null, null);

        // Assert
        Assert.Equal(2, result.Count());
    }
}
