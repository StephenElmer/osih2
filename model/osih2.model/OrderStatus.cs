namespace osih2.model;

/// <summary>
/// Represents the normalized status of an order.
/// All orders from both systems are converted to these standard status values.
/// </summary>
public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Completed,
    Cancelled
}

/// <summary>
/// Extension methods for OrderStatus conversion and formatting.
/// </summary>
public static class OrderStatusExtensions
{
    /// <summary>
    /// Converts a System A status code to the normalized OrderStatus enum.
    /// System A uses: PEND, PROC, SHIP, COMP, CANC
    /// </summary>
    public static OrderStatus FromSystemACode(string code)
    {
        return code switch
        {
            "PEND" => OrderStatus.Pending,
            "PROC" => OrderStatus.Processing,
            "SHIP" => OrderStatus.Shipped,
            "COMP" => OrderStatus.Completed,
            "CANC" => OrderStatus.Cancelled,
            _ => throw new ArgumentException($"Unknown System A status code: {code}", nameof(code))
        };
    }

    /// <summary>
    /// Converts a System B numeric status code to the normalized OrderStatus enum.
    /// System B uses: 1=Pending, 2=Processing, 3=Shipped, 4=Completed, 5=Cancelled
    /// </summary>
    public static OrderStatus FromSystemBCode(int code)
    {
        return code switch
        {
            1 => OrderStatus.Pending,
            2 => OrderStatus.Processing,
            3 => OrderStatus.Shipped,
            4 => OrderStatus.Completed,
            5 => OrderStatus.Cancelled,
            _ => throw new ArgumentException($"Unknown System B status code: {code}", nameof(code))
        };
    }

    /// <summary>
    /// Converts an OrderStatus enum to its user-friendly string representation.
    /// </summary>
    public static string ToFriendlyString(this OrderStatus status)
    {
        return status.ToString();
    }
}
