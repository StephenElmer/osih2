using Xunit;

namespace osih2.model.tests;

public class OrderTests
{
    [Fact]
    public void Order_CreateWithValidData_Succeeds()
    {
        // Arrange & Act
        var order = new Order(
            OrderId: "A-2024-1001",
            SourceSystem: "SystemA",
            CustomerName: "Acme Laboratory Services",
            OrderDate: "2024-11-15",
            TotalAmount: 2450.00m,
            Status: "Processing"
        );

        // Assert
        Assert.Equal("A-2024-1001", order.OrderId);
        Assert.Equal("SystemA", order.SourceSystem);
        Assert.Equal("Acme Laboratory Services", order.CustomerName);
        Assert.Equal("2024-11-15", order.OrderDate);
        Assert.Equal(2450.00m, order.TotalAmount);
        Assert.Equal("Processing", order.Status);
    }

    [Fact]
    public void Order_ValueEquality_TwoIdenticalOrdersAreEqual()
    {
        // Arrange
        var order1 = new Order("A-2024-1001", "SystemA", "Acme", "2024-11-15", 2450.00m, "Processing");
        var order2 = new Order("A-2024-1001", "SystemA", "Acme", "2024-11-15", 2450.00m, "Processing");

        // Act & Assert
        Assert.Equal(order1, order2);
    }

    [Fact]
    public void Order_ValueEquality_DifferentOrdersAreNotEqual()
    {
        // Arrange
        var order1 = new Order("A-2024-1001", "SystemA", "Acme", "2024-11-15", 2450.00m, "Processing");
        var order2 = new Order("A-2024-1002", "SystemA", "Acme", "2024-11-15", 2450.00m, "Processing");

        // Act & Assert
        Assert.NotEqual(order1, order2);
    }

    [Fact]
    public void Order_IsImmutable()
    {
        // Arrange
        var order = new Order("A-2024-1001", "SystemA", "Acme", "2024-11-15", 2450.00m, "Processing");

        // Act & Assert - verify we cannot modify properties
        // Records are immutable by default, this test verifies the behavior
        Assert.IsType<Order>(order);
        // Attempting to "modify" via with expression creates a new instance
        var modifiedOrder = order with { OrderId = "A-2024-1002" };
        Assert.NotEqual(order, modifiedOrder);
        Assert.Equal("A-2024-1001", order.OrderId); // Original unchanged
    }
}
