namespace osih2.data;

/// <summary>
/// Helper class for date format conversions between different systems.
/// Converts from System A (ISO 8601) and System B (US MM/DD/YYYY) formats to standard ISO format.
/// </summary>
public static class DateHelper
{
    /// <summary>
    /// Converts US date format (MM/DD/YYYY) to ISO format (YYYY-MM-DD).
    /// Used for System B orders.
    /// </summary>
    /// <param name="usDate">Date string in MM/DD/YYYY format (e.g., "11/15/2024")</param>
    /// <returns>Date string in YYYY-MM-DD format (e.g., "2024-11-15")</returns>
    public static string ConvertUsDateToIso(string usDate)
    {
        if (string.IsNullOrWhiteSpace(usDate))
            throw new ArgumentException("Date cannot be null or empty", nameof(usDate));

        try
        {
            // Parse MM/DD/YYYY format
            if (!DateTime.TryParseExact(usDate, "MM/dd/yyyy", 
                System.Globalization.CultureInfo.InvariantCulture, 
                System.Globalization.DateTimeStyles.None, 
                out var date))
            {
                throw new ArgumentException($"Invalid date format: {usDate}. Expected MM/DD/YYYY");
            }

            // Return in ISO format YYYY-MM-DD
            return date.ToString("yyyy-MM-dd");
        }
        catch (Exception ex) when (!(ex is ArgumentException))
        {
            throw new ArgumentException($"Failed to convert date '{usDate}' from US format (MM/DD/YYYY) to ISO format", nameof(usDate), ex);
        }
    }

    /// <summary>
    /// Validates that a date string is in ISO format (YYYY-MM-DD).
    /// Used to ensure System A dates are properly formatted.
    /// </summary>
    /// <param name="isoDate">Date string to validate</param>
    /// <returns>True if valid ISO format, false otherwise</returns>
    public static bool IsValidIsoDate(string isoDate)
    {
        if (string.IsNullOrWhiteSpace(isoDate))
            return false;

        return DateTime.TryParseExact(isoDate, "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out _);
    }

    /// <summary>
    /// Compares two ISO format dates for ordering.
    /// </summary>
    /// <param name="date1">First date in ISO format (YYYY-MM-DD)</param>
    /// <param name="date2">Second date in ISO format (YYYY-MM-DD)</param>
    /// <returns>Negative if date1 < date2, zero if equal, positive if date1 > date2</returns>
    public static int CompareIsoDates(string date1, string date2)
    {
        if (!IsValidIsoDate(date1))
            throw new ArgumentException($"Invalid ISO date format: {date1}", nameof(date1));
        if (!IsValidIsoDate(date2))
            throw new ArgumentException($"Invalid ISO date format: {date2}", nameof(date2));

        return string.Compare(date1, date2, StringComparison.Ordinal);
    }
}
