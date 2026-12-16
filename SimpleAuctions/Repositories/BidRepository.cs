using MySqlConnector;
using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Repositories;

public class BidRepository(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    // Hämtar alla bud för en auktion.
    public async Task<List<Bid>> GetByAuction(int auctionId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand("""
            SELECT id, amount, time, buyer_id, auction_id FROM bids
            WHERE auction_id = @auction ORDER BY amount DESC, id;
            """, connection);

        command.Parameters.AddWithValue("@auction", auctionId);

        await using var reader = await command.ExecuteReaderAsync();

        List<Bid> bids = [];

        while (await reader.ReadAsync())
            bids.Add(new Bid(
                reader.GetInt32("id"),
                reader.GetDecimal("amount"),
                new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime("time"), DateTimeKind.Utc)),
                reader.GetInt32("buyer_id"),
                reader.GetInt32("auction_id")));

        return bids;
    }

    // Kontrollerar samtliga budregler innan budet sparas.
    public async Task<(Bid? Bid, string? Error, bool Found)> Create(
        int auctionId, decimal amount, int buyerId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        int sellerId;
        decimal startingPrice;
        DateTimeOffset startTime;
        DateTimeOffset endTime;

        // Hämtar uppgifterna som behövs för att kontrollera budet.
        await using (var command = new MySqlCommand("""
            SELECT seller_id, starting_price, start_time, end_time
            FROM auctions WHERE id = @id;
            """, connection))
        {
            command.Parameters.AddWithValue("@id", auctionId);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return (null, "Auction not found.", false);

            sellerId = reader.GetInt32("seller_id");
            startingPrice = reader.GetDecimal("starting_price");

            startTime = new DateTimeOffset(
                DateTime.SpecifyKind(reader.GetDateTime("start_time"), DateTimeKind.Utc));

            endTime = new DateTimeOffset(
                DateTime.SpecifyKind(reader.GetDateTime("end_time"), DateTimeKind.Utc));
        }

        // Kontrollerar att budbeloppet är giltigt.
        string? error = BidRules.Validate(amount);

        if (error is not null)
            return (null, error, true);

        // Ägaren får inte buda på sin egen auktion.
        if (sellerId == buyerId)
            return (null, "You cannot bid on your own auction.", true);

        var now = DateTimeOffset.UtcNow;

        // Kontrollerar att auktionen har börjat.
        error = BidRules.ValidateStartTime(startTime, now);

        if (error is not null)
            return (null, error, true);

        // Kontrollerar att auktionen inte har avslutats.
        error = BidRules.ValidateAuctionOpen(endTime, now);

        if (error is not null)
            return (null, error, true);

        decimal? currentHighestBid = null;

        // Hämtar det högsta befintliga budet.
        await using (var command = new MySqlCommand(
            "SELECT MAX(amount) FROM bids WHERE auction_id = @auction;",
            connection))
        {
            command.Parameters.AddWithValue("@auction", auctionId);

            var highestBid = await command.ExecuteScalarAsync();

            if (highestBid is not null && highestBid != DBNull.Value)
                currentHighestBid = Convert.ToDecimal(highestBid);
        }

        // Kontrollerar startpriset om inga tidigare bud finns.
        if (currentHighestBid is null)
        {
            error = BidRules.ValidateFirstBid(amount, startingPrice);
        }
        else
        {
            // Nästa bud måste vara högre än det tidigare budet.
            error = BidRules.ValidateHigherBid(amount, currentHighestBid);
        }

        if (error is not null)
            return (null, error, true);

        // Sparar budet när alla kontroller har godkänts.
        await using var insert = new MySqlCommand("""
            INSERT INTO bids (amount, time, buyer_id, auction_id)
            VALUES (@amount, @time, @buyer, @auction);
            """, connection);

        insert.Parameters.AddWithValue("@amount", amount);
        insert.Parameters.AddWithValue("@time", now.UtcDateTime);
        insert.Parameters.AddWithValue("@buyer", buyerId);
        insert.Parameters.AddWithValue("@auction", auctionId);

        await insert.ExecuteNonQueryAsync();

        var bid = new Bid(
            checked((int)insert.LastInsertedId),
            amount,
            now,
            buyerId,
            auctionId);

        return (bid, null, true);
    }
}