namespace osih2.model;

/// <summary>
/// Represents a unified order from either System A or System B.
/// All orders are normalized to use consistent date format (ISO 8601) and status values.
/// </summary>
public record Order(
    string OrderId,
    string SourceSystem,
    string CustomerName,
    string OrderDate,      // ISO format: YYYY-MM-DD
    decimal TotalAmount,
    string Status);        // Normalized: Pending, Processing, Shipped, Completed, Cancelled
