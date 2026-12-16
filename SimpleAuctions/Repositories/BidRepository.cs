using MySqlConnector;
using SimpleAuctions.Models;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Repositories;

public class BidRepository(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    // Hämtar alla bud för en specifik auktion.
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
            bids.Add(new Bid(reader.GetInt32("id"), reader.GetDecimal("amount"),
                new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime("time"), DateTimeKind.Utc)),
                reader.GetInt32("buyer_id"), reader.GetInt32("auction_id")));

        return bids;
    }

    // Kontrollerar att budet följer våra regler innan det sparas.
    public async Task<(Bid? Bid, string? Error, bool Found)> Create(
        int auctionId, decimal amount, int buyerId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        decimal startingPrice;
        DateTimeOffset startTime;

        // Hämtar startpris och starttid för att kunna kontrollera de nya budreglerna.
        await using (var command = new MySqlCommand(
            "SELECT starting_price, start_time FROM auctions WHERE id = @id;", connection))
        {
            command.Parameters.AddWithValue("@id", auctionId);

            await using var reader = await command.ExecuteReaderAsync();

            // Returnerar ett fel om auktionen inte finns.
            if (!await reader.ReadAsync())
                return (null, "Auction not found.", false);

            startingPrice = reader.GetDecimal("starting_price");

            startTime = new DateTimeOffset(
                DateTime.SpecifyKind(reader.GetDateTime("start_time"), DateTimeKind.Utc));
        }

        // Kontrollerar att budbeloppet är giltigt.
        string? error = BidRules.Validate(amount);

        if (error is not null)
            return (null, error, true);

        var now = DateTimeOffset.UtcNow;

        // Ny regel: Bud får inte läggas innan auktionen börjar.
        error = BidRules.ValidateStartTime(startTime, now);

        if (error is not null)
            return (null, error, true);

        // Kontrollerar om auktionen redan har några bud.
        await using (var command = new MySqlCommand(
            "SELECT COUNT(*) FROM bids WHERE auction_id = @auction;", connection))
        {
            command.Parameters.AddWithValue("@auction", auctionId);

            long bidCount = Convert.ToInt64(await command.ExecuteScalarAsync());

            // Ny regel: Första budet måste vara minst lika högt som startpriset.
            if (bidCount == 0)
            {
                error = BidRules.ValidateFirstBid(amount, startingPrice);

                if (error is not null)
                    return (null, error, true);
            }
        }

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
            amount, now, buyerId, auctionId);

        return (bid, null, true);
    }
}
