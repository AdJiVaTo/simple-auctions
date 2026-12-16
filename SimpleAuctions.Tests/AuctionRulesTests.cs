// Denna testklass innehåller enhetstester för validering av auktioner.
// Vi kontrollerar namn, beskrivning, kategori, startpris, starttid och sluttid enligt våra regler i Requirements.md.
// Vi utgår från TDD, så testerna skrivs innan vi lägger till funktionaliteten


// Vi följer kraven från skolan på att testa grundläggande funktionalitet med xUnit 
// och att utveckla ny funktionalitet parallellt med tester vi gör.

using SimpleAuctions.Rules;
using Xunit;

namespace SimpleAuctions.Tests;

public class AuctionRulesTests
{

  // Testar att giltiga auktionsuppgifter godkänns.
  [Fact]
  public void Validate_ShouldReturnNull_WhenAuctionIsValid()
  {
    // Arrange - skapar gitliga uppgifter för en auktion
    string name = "PS5";
    string description = "PlayStation 5 in good condition";
    string category = "Electronics";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow;
    DateTimeOffset endTime = startTime.AddDays(1);

    // Act - Validering
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Kontrollerar att inget valideringsfel retuneras
    // och null betdyer att uppgifterna är giltiga
    Assert.Null(result);
  }

  // Testar att tomma auktionsnamn nekas.
  [Theory]
  [InlineData("")] // Tomt namn.
  [InlineData("   ")] // Namn med mellanslag bara.
  public void Validate_ShouldReturnError_WhenNameIsEmpty(string name)
  {
    // Arrange - Förbereder auktionsuppgifter.
    string description = "PlayStation 5";
    string category = "Electronics";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow;
    DateTimeOffset endTime = startTime.AddDays(1);

    // Act - Validerar uppgifterna.
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Kontrollerar att ett fel returneras.
    Assert.NotNull(result);
  }

  // Testar att en auktion måste ha en beskrivning.
  // Lämanr description tom
  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  public void Validate_ShouldReturnError_WhenDescriptionIsEmpty(string description)
  {
    // Arrange - Alla uppgifter förutom beskrivningen är giltiga.
    string name = "PS5";
    string category = "Electronics";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow;
    DateTimeOffset endTime = startTime.AddDays(1);

    // Act - Skickar uppgifterna till valideringsmetoden.
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Vi förväntar oss ett fel eftersom beskrivningen saknas.
    Assert.NotNull(result);
  }

  // Testar att ogiltiga kategorier skall nekas.
  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  [InlineData("Clothing")]
  public void Validate_ShouldReturnError_WhenCategoryIsInvalid(string category)
  {
    // Arrange 
    string name = "PS5";
    string description = "PlayStation 5";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow;
    DateTimeOffset endTime = startTime.AddDays(1);

    // Act
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Vi förväntar oss ett fel eftersom kategorin är ogiltig.
    Assert.NotNull(result);
  }

  // Testar att namn längre än 200 tecken nekas.
  [Fact]
  public void Validate_ShouldReturnError_WhenNameIsTooLong()
  {
    // Arrange - Skapar ett namn med 201 tecken.
    string name = new string('A', 201);
    string description = "PlayStation 5";
    string category = "Electronics";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow;
    DateTimeOffset endTime = startTime.AddDays(1);

    // Act 
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Vi förväntar oss ett fel eftersom namnet är för långt.
    Assert.NotNull(result);
  }

  // Testar att ogiltiga startpriser nekas.
  [Theory]
  [InlineData("0")]
  [InlineData("-100")]
  [InlineData("100.123")]
  public void Validate_ShouldReturnError_WhenStartingPriceIsInvalid(string input)
  {
    // Arrange
    string name = "PS5";
    string description = "PlayStation 5";
    string category = "Electronics";
    decimal startingPrice = decimal.Parse(
        input, System.Globalization.CultureInfo.InvariantCulture);
    DateTimeOffset startTime = DateTimeOffset.UtcNow;
    DateTimeOffset endTime = startTime.AddDays(1);

    // Act
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Vi förväntar oss ett fel eftersom startpriset är ogiltigt.
    Assert.NotNull(result);
  }

  // Testar att sluttiden måste vara senare än starttiden.
  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  public void Validate_ShouldReturnError_WhenEndTimeIsInvalid(int days)
  {
    // Arrange - Sluttiden är samma som eller tidigare än starttiden.
    string name = "PS5";
    string description = "PlayStation 5";
    string category = "Electronics";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow.AddDays(2);
    DateTimeOffset endTime = startTime.AddDays(days);

    // Act
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Vi förväntar oss ett fel eftersom tiderna är ogiltiga.
    Assert.NotNull(result);
  }

  // Testar att auktioner med passerad sluttid nekas.
  [Fact]
  public void Validate_ShouldReturnError_WhenEndTimeIsInThePast()
  {
    // Arrange - Både starttiden och sluttiden har passerat.
    string name = "PS5";
    string description = "PlayStation 5";
    string category = "Electronics";
    decimal startingPrice = 100;
    DateTimeOffset startTime = DateTimeOffset.UtcNow.AddDays(-2);
    DateTimeOffset endTime = DateTimeOffset.UtcNow.AddDays(-1);

    // Act - Validerar auktionsuppgifterna.
    var result = AuctionRules.Validate(
        name, description, category,
        startingPrice, startTime, endTime);

    // Assert - Vi förväntar oss ett fel eftersom auktionen redan har slutat.
    Assert.NotNull(result);
  }
}