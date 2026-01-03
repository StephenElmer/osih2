using Xunit;

namespace osih2.data.tests;

public class DateHelperTests
{
    [Fact]
    public void ConvertUsDateToIso_ValidDate_ConvertsCorrectly()
    {
        // Arrange
        var usDate = "11/15/2024";

        // Act
        var result = DateHelper.ConvertUsDateToIso(usDate);

        // Assert
        Assert.Equal("2024-11-15", result);
    }

    [Fact]
    public void ConvertUsDateToIso_SingleDigitMonth_ConvertsCorrectly()
    {
        // Arrange
        var usDate = "01/05/2024";

        // Act
        var result = DateHelper.ConvertUsDateToIso(usDate);

        // Assert
        Assert.Equal("2024-01-05", result);
    }

    [Fact]
    public void ConvertUsDateToIso_InvalidFormat_ThrowsException()
    {
        // Arrange
        var usDate = "2024-11-15"; // Wrong format

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DateHelper.ConvertUsDateToIso(usDate));
    }

    [Fact]
    public void ConvertUsDateToIso_EmptyString_ThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => DateHelper.ConvertUsDateToIso(""));
    }

    [Fact]
    public void IsValidIsoDate_ValidDate_ReturnsTrue()
    {
        // Arrange & Act
        var result = DateHelper.IsValidIsoDate("2024-11-15");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidIsoDate_InvalidFormat_ReturnsFalse()
    {
        // Arrange & Act
        var result = DateHelper.IsValidIsoDate("11/15/2024");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidIsoDate_EmptyString_ReturnsFalse()
    {
        // Arrange & Act
        var result = DateHelper.IsValidIsoDate("");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidIsoDate_InvalidDate_ReturnsFalse()
    {
        // Arrange & Act
        var result = DateHelper.IsValidIsoDate("2024-13-45");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CompareIsoDates_Date1BeforeDate2_ReturnsNegative()
    {
        // Arrange & Act
        var result = DateHelper.CompareIsoDates("2024-11-15", "2024-11-20");

        // Assert
        Assert.True(result < 0);
    }

    [Fact]
    public void CompareIsoDates_Date1AfterDate2_ReturnsPositive()
    {
        // Arrange & Act
        var result = DateHelper.CompareIsoDates("2024-11-20", "2024-11-15");

        // Assert
        Assert.True(result > 0);
    }

    [Fact]
    public void CompareIsoDates_SameDates_ReturnsZero()
    {
        // Arrange & Act
        var result = DateHelper.CompareIsoDates("2024-11-15", "2024-11-15");

        // Assert
        Assert.Equal(0, result);
    }
}
