namespace SimpleAuctions.Rules;

// Samlar valideringsreglerna för budgivning enligt Requirements.md.
public static class BidRules
{
    // Kontrollerar att budbeloppet är giltigt.
    public static string? Validate(decimal amount)
    {
        if (amount <= 0)
            return "Amount must be greater than zero.";

        if (decimal.Round(amount, 2) != amount)
            return "Amount must have at most two decimal places.";

        return null;
    }

    // Kontrollerar att första budet uppfyller startpriset.
    public static string? ValidateFirstBid(decimal amount, decimal startingPrice)
    {
        if (amount < startingPrice)
            return "First bid must be equal to or greater than the starting price.";

        return null;
    }

    // Kontrollerar att auktionen har börjat.
    public static string? ValidateStartTime(
        DateTimeOffset startTime, DateTimeOffset bidTime)
    {
        if (bidTime < startTime)
            return "Auction has not started.";

        return null;
    }

    // Kontrollerar att nästa bud är högre än det tidigare budet.
    public static string? ValidateHigherBid(
        decimal amount, decimal? currentHighestBid)
    {
        if (currentHighestBid.HasValue && amount <= currentHighestBid.Value)
            return "Your bid must be higher than the current highest bid.";

        return null;
    }

    // Kontrollerar att auktionen inte har avslutats.
    public static string? ValidateAuctionOpen(
        DateTimeOffset endTime, DateTimeOffset now)
    {
        if (now >= endTime)
            return "Auction has ended.";

        return null;
    }
}