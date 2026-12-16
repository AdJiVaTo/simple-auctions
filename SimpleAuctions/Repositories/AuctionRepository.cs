
using MySqlConnector;
using SimpleAuctions.Models;

namespace SimpleAuctions.Repositories;

// Repositoryt har uppdaterats för att kunna spara och hämta
// de nya auktionsfälten enligt Requirements.md.
public class AuctionRepository(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    // Hämtar alla auktioner inklusive de nya fälten.
    public async Task<List<Auction>> GetAll()
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand("""
            SELECT id, name, description, category, starting_price,
                   start_time, end_time, seller_id
            FROM auctions ORDER BY id;
            """, connection);

        await using var reader = await command.ExecuteReaderAsync();

        List<Auction> auctions = [];

        while (await reader.ReadAsync())
            auctions.Add(ReadAuction(reader));

        return auctions;
    }

    // Hämtar en specifik auktion med hjälp av dess ID.
    public async Task<Auction?> GetById(int id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand("""
            SELECT id, name, description, category, starting_price,
                   start_time, end_time, seller_id
            FROM auctions WHERE id = @id;
            """, connection);

        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? ReadAuction(reader) : null;
    }

    // Tar emot och sparar alla obligatoriska auktionsuppgifter.
    public async Task<Auction> Create(
        string name,
        string description,
        string category,
        decimal startingPrice,
        DateTimeOffset startTime,
        DateTimeOffset endTime,
        int sellerId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand("""
            INSERT INTO auctions
                (name, description, category, starting_price,
                 start_time, end_time, seller_id)
            VALUES
                (@name, @description, @category, @startingPrice,
                 @start, @end, @seller);
            """, connection);

        // Kopplar auktionsuppgifterna till SQL-frågan.
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@description", description);
        command.Parameters.AddWithValue("@category", category);
        command.Parameters.AddWithValue("@startingPrice", startingPrice);
        command.Parameters.AddWithValue("@start", startTime.UtcDateTime);
        command.Parameters.AddWithValue("@end", endTime.UtcDateTime);
        command.Parameters.AddWithValue("@seller", sellerId);

        await command.ExecuteNonQueryAsync();

        // Returnerar auktionen som precis har sparats.
        return new Auction(
            checked((int)command.LastInsertedId),
            name,
            description,
            category,
            startingPrice,
            startTime.ToUniversalTime(),
            endTime.ToUniversalTime(),
            sellerId);
    }

    // Läser uppgifterna från databasen och skapar ett Auction-objekt.
    private static Auction ReadAuction(MySqlDataReader reader) => new(
        reader.GetInt32("id"),
        reader.GetString("name"),
        reader.GetString("description"),
        reader.GetString("category"),
        reader.GetDecimal("starting_price"),
        new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime("start_time"), DateTimeKind.Utc)),
        new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime("end_time"), DateTimeKind.Utc)),
        reader.GetInt32("seller_id"));
}