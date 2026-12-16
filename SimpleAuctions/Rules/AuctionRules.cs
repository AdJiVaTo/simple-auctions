namespace SimpleAuctions.Rules;

// Klassen som samlar valideringsregler för auktioner
public static class AuctionRules
{
  public static string? Validate(
      string name,
      string description,
      string category,
      decimal startingPrice,
      DateTimeOffset startTime,
      DateTimeOffset endTime)

  {
    // Kontrollerar att namnet inte är tomt eller bara innehåller mellanslag.
    if (string.IsNullOrWhiteSpace(name))
    {
      return "Name is required.";
    }

    // Auktionen måste ha en beskrivning.
    if (string.IsNullOrWhiteSpace(description))
    {
      return "Description is required.";
    }

    // Kollar om namnet är för långt.
    if (name.Trim().Length > 200)
    {
      return "Name cannot exceed 200 characters.";
    }

    // Kontrollerar att kategorin är Electronics.
    if (category != "Electronics")
    {
      return "Invalid category.";
    }

    // Startpriset måste vara positivt.
    if (startingPrice <= 0)
    {
      return "Starting price must be greater than zero.";
    }

    // Kontrollerar att startpriset anges i hela ören.
    if (decimal.Round(startingPrice, 2) != startingPrice)
    {
      return "Invalid starting price decimals.";
    }

    // Kontrollerar att sluttiden är efter starttiden.
    if (endTime <= startTime)
    {
      return "End time must be after start time.";
    }

    // Kontrollerar att sluttiden inte har passerat.
    if (endTime <= DateTimeOffset.UtcNow)
    {
      return "End time must be in the future.";
    }
    return null;
  }
}