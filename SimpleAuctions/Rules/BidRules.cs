namespace SimpleAuctions.Rules;

public static class BidRules
{
    public static string? Validate(decimal amount)
    {
        if (amount < 1)
            return "Amount must be at least 1.";

        if (decimal.Round(amount, 2) != amount)
            return "Amount must have at most two decimal places.";

        return null;
    }

    public static string? ValidateHigherBid(decimal amount, decimal? currentHighestBid)
    {
        if (currentHighestBid.HasValue && amount <= currentHighestBid.Value)
            return "Your bid must be higher than the current highest bid.";

        return null;
    }

    public static string? ValidateAuctionOpen(DateTimeOffset endTime, DateTimeOffset now)
    {
        if (now >= endTime)
            return "Auction has ended.";

        return null;
    }
}