using Xunit;

namespace osih2.model.tests;

public class OrderStatusTests
{
    [Fact]
    public void FromSystemACode_PEND_ReturnsPending()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemACode("PEND");

        // Assert
        Assert.Equal(OrderStatus.Pending, result);
    }

    [Fact]
    public void FromSystemACode_PROC_ReturnsProcessing()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemACode("PROC");

        // Assert
        Assert.Equal(OrderStatus.Processing, result);
    }

    [Fact]
    public void FromSystemACode_SHIP_ReturnsShipped()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemACode("SHIP");

        // Assert
        Assert.Equal(OrderStatus.Shipped, result);
    }

    [Fact]
    public void FromSystemACode_COMP_ReturnsCompleted()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemACode("COMP");

        // Assert
        Assert.Equal(OrderStatus.Completed, result);
    }

    [Fact]
    public void FromSystemACode_CANC_ReturnsCancelled()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemACode("CANC");

        // Assert
        Assert.Equal(OrderStatus.Cancelled, result);
    }

    [Fact]
    public void FromSystemACode_InvalidCode_ThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => OrderStatusExtensions.FromSystemACode("INVALID"));
    }

    [Fact]
    public void FromSystemBCode_1_ReturnsPending()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemBCode(1);

        // Assert
        Assert.Equal(OrderStatus.Pending, result);
    }

    [Fact]
    public void FromSystemBCode_2_ReturnsProcessing()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemBCode(2);

        // Assert
        Assert.Equal(OrderStatus.Processing, result);
    }

    [Fact]
    public void FromSystemBCode_3_ReturnsShipped()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemBCode(3);

        // Assert
        Assert.Equal(OrderStatus.Shipped, result);
    }

    [Fact]
    public void FromSystemBCode_4_ReturnsCompleted()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemBCode(4);

        // Assert
        Assert.Equal(OrderStatus.Completed, result);
    }

    [Fact]
    public void FromSystemBCode_5_ReturnsCancelled()
    {
        // Arrange & Act
        var result = OrderStatusExtensions.FromSystemBCode(5);

        // Assert
        Assert.Equal(OrderStatus.Cancelled, result);
    }

    [Fact]
    public void FromSystemBCode_InvalidCode_ThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => OrderStatusExtensions.FromSystemBCode(99));
    }

    [Fact]
    public void ToFriendlyString_Pending_ReturnsPending()
    {
        // Arrange & Act
        var result = OrderStatus.Pending.ToFriendlyString();

        // Assert
        Assert.Equal("Pending", result);
    }

    [Fact]
    public void ToFriendlyString_Processing_ReturnsProcessing()
    {
        // Arrange & Act
        var result = OrderStatus.Processing.ToFriendlyString();

        // Assert
        Assert.Equal("Processing", result);
    }
}
