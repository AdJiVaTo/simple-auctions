using System.Globalization;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Tests;

public class BidRulesTests
{
    private const string NotPositiveError = "Amount must be greater than zero.";
    private const string TooManyDecimalsError = "Amount must have at most two decimal places.";
    private const string BidNotHigherError = "Your bid must be higher than the current highest bid.";
    private const string AuctionEndedError = "Auction has ended.";

    [Theory]
    [InlineData("100.50")] // regular two decimals
    [InlineData("100")]    // integer
    [InlineData("1.01")]   // lowest positive amount
    [InlineData("99.99")]  // on the edge of two decimals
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
    [InlineData("0")]     // limit value
    [InlineData("-10")]   // negative
    [InlineData("-0.01")] // negative, just under zero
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
    [InlineData("1.001")]   // Three decimals, close to zero
    [InlineData("1.009")]   // Three decimals, just under a cent
    public void Validate_ShouldReturnDecimalError_WhenAmountHasMoreThanTwoDecimals(string input)
    {
        // Arrange
        decimal amount = decimal.Parse(input, CultureInfo.InvariantCulture);

        // Act
        var result = BidRules.Validate(amount);

        // Assert
        Assert.Equal(TooManyDecimalsError, result);
    }

    [Theory]
    [InlineData("100", "90")]
    [InlineData("100", "100")]
    [InlineData("100", "99.99")]
    public void ValidateHigherBid_ShouldReturnError_WhenBidIsNotHigher(string current, string newBid)
    {
        // Arrange
        decimal currentBid = decimal.Parse(current, CultureInfo.InvariantCulture);
        decimal amount = decimal.Parse(newBid, CultureInfo.InvariantCulture);

        // Act
        var result = BidRules.ValidateHigherBid(amount, currentBid);

        // Assert
        Assert.Equal(BidNotHigherError, result);
    }

    [Fact]
    public void ValidateHigherBid_ShouldReturnNull_WhenBidIsHigher()
    {
        // Act
        var result = BidRules.ValidateHigherBid(100.01m, 100m);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ValidateAuctionOpen_ShouldReturnError_WhenAuctionHasEnded()
    {
        // Arrange
        var endTime = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

        // Act
        var result = BidRules.ValidateAuctionOpen(endTime, now);

        // Assert
        Assert.Equal(AuctionEndedError, result);
    }

    [Fact]
    public void ValidateAuctionOpen_ShouldReturnNull_WhenAuctionIsStillOpen()
    {
        // Arrange
        var endTime = new DateTimeOffset(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var now = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

        // Act
        var result = BidRules.ValidateAuctionOpen(endTime, now);

        // Assert
        Assert.Null(result);
    }

    // Testar att första budet uppfyller startpriset.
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

        // Assert - Kontrollerar att resultatet är som förväntat.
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
        // Arrange - Skapar starttiden och tiden för budet.
        DateTimeOffset startTime = DateTimeOffset.UtcNow;
        DateTimeOffset bidTime = startTime.AddMinutes(minutes);

        // Act - Kontrollerar om auktionen har börjat.
        var result = BidRules.ValidateStartTime(startTime, bidTime);

        // Assert - Kontrollerar att resultatet är som förväntat.
        if (isValid)
            Assert.Null(result);
        else
            Assert.NotNull(result);
    }
}