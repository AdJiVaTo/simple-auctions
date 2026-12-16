using MySqlConnector;
using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Repositories;

public class BidRepository(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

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

    public async Task<(Bid? Bid, string? Error, bool Found)> Create(
        int auctionId, decimal amount, int buyerId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        string? error = BidRules.Validate(amount);
        if (error is not null)
            return (null, error, true);

        int sellerId;
        DateTime endTime;

        await using (var command = new MySqlCommand(
            "SELECT seller_id, end_time FROM auctions WHERE id = @id;",
            connection))
        {
            command.Parameters.AddWithValue("@id", auctionId);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return (null, "Auction not found.", false);

            sellerId = reader.GetInt32("seller_id");
            endTime = DateTime.SpecifyKind(reader.GetDateTime("end_time"), DateTimeKind.Utc);
        }

        if (sellerId == buyerId)
            return (null, "You cannot bid on your own auction.", true);

        var auctionError = BidRules.ValidateAuctionOpen(
            new DateTimeOffset(endTime),
            DateTimeOffset.UtcNow);

        if (auctionError is not null)
            return (null, auctionError, true);

        decimal? currentHighestBid = null;

        await using (var command = new MySqlCommand(
            "SELECT MAX(amount) FROM bids WHERE auction_id = @auction;",
            connection))
        {
            command.Parameters.AddWithValue("@auction", auctionId);

            var highestBid = await command.ExecuteScalarAsync();

            if (highestBid is not null && highestBid != DBNull.Value)
                currentHighestBid = Convert.ToDecimal(highestBid);
        }

        var bidError = BidRules.ValidateHigherBid(amount, currentHighestBid);
        if (bidError is not null)
            return (null, bidError, true);

        var now = DateTimeOffset.UtcNow;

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