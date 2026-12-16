namespace SimpleAuctions.Rules;

public static class BidRules
{
    public static string? Validate(decimal amount)
    {
        if (amount <= 0)
            return "Amount must be greater than zero.";

        if (decimal.Round(amount, 2) != amount)
            return "Amount must have at most two decimal places.";

        return null;
    }

    // Kontrollerar att första budet inte är lägre än startpriset.
    public static string? ValidateFirstBid(decimal amount, decimal startingPrice)
    {
        if (amount < startingPrice)
        {
            return "First bid must be equal to or greater than the starting price.";
        }

        return null;
    }

    // Kontrollerar att auktionen har börjat innan ett bud läggs.
    public static string? ValidateStartTime(
        DateTimeOffset startTime, DateTimeOffset bidTime)
    {
        if (bidTime < startTime)
        {
            return "Auction has not started.";
        }

        return null;
    }
}