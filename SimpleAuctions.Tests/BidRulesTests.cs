using System.Globalization;
using SimpleAuctions.Rules;
namespace SimpleAuctions.Tests;
public class BidRulesTests
{
    private const string NotPositiveError = "Amount must be greater than zero.";
    private const string TooManyDecimalsError = "Amount must have at most two decimal places.";
    [Theory]
    [InlineData("100.50")]  // regular two decimals
    [InlineData("100")]     // intenger
    [InlineData("0.01")]    // lowest positive amount
    [InlineData("99.99")]   // on the edge of two decimals
    public void Validate_ShouldReturnNull_WhenAmountIsValid(string input)
    {
        // Arrange
        decimal amount = decimal.Parse(input, CultureInfo.InvariantCulture);
        // Act
        var result = BidRules.Validate(amount);
        // Assert
        Assert.Null(result);
    }
    [Theory]
    [InlineData("0")]       // limit value
    [InlineData("-10")]     // negative
    [InlineData("-0.01")]   // negative, just under zero
    public void Validate_ShouldReturnNotPositiveError_WhenAmountIsZeroOrNegative(string input)
    {
        // Arrange
        decimal amount = decimal.Parse(input, CultureInfo.InvariantCulture);
        // Act
        var result = BidRules.Validate(amount);
        // Assert
        Assert.Equal(NotPositiveError, result);
    }
    [Theory]
    [InlineData("100.555")] // Three decimals
    [InlineData("0.001")]   // Three decimals, close to zero
    [InlineData("0.009")]   // Three decimals, just under a cent
    public void Validate_ShouldReturnDecimalError_WhenAmountHasMoreThanTwoDecimals(string input)
    {
        // Arrange
        decimal amount = decimal.Parse(input, CultureInfo.InvariantCulture);
        // Act
        var result = BidRules.Validate(amount);
        // Assert
        Assert.Equal(TooManyDecimalsError, result);
    }

    // Testar att första budet måste vara minst lika högt som startpriset.
    [Theory]
    [InlineData(99, false)]
    [InlineData(100, true)]
    [InlineData(101, true)]
    public void ValidateFirstBid_ShouldFollowStartingPrice(int amount, bool isValid)
    {
        // Arrange - Auktionen har ett startpris på 100 kr.
        decimal startingPrice = 100;

        // Act - Kontrollerar budet mot startpriset.
        var result = BidRules.ValidateFirstBid(amount, startingPrice);

        // Assert - Kontrollerar om budet godkänns eller nekas.
        if (isValid)
            Assert.Null(result);
        else
            Assert.NotNull(result);
    }

    // Testar att bud inte får läggas innan auktionen börjar.
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    public void ValidateStartTime_ShouldFollowAuctionStart(int minutes, bool isValid)
    {
        // Arrange - Skapar en starttid och en tid för budet.
        DateTimeOffset startTime = DateTimeOffset.UtcNow;
        DateTimeOffset bidTime = startTime.AddMinutes(minutes);

        // Act - Kontrollerar om auktionen har börjat.
        var result = BidRules.ValidateStartTime(startTime, bidTime);

        // Assert - Kontrollerar om budet godkänns eller nekas.
        if (isValid)
            Assert.Null(result);
        else
            Assert.NotNull(result);
    }
}