using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace SimpleAuctions.IntegrationTests.Infrastructure;

public class TestDatabase
{
    public string ConnectionString { get; }

    public TestDatabase()
    {
        ConnectionString = Environment.GetEnvironmentVariable(
            "SIMPLE_AUCTION_TEST_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "Missing test database connection string.");

        var settings = new MySqlConnectionStringBuilder(ConnectionString);

        if (settings.Database != "user05_test" ||
            settings.UserID != "user05")
        {
            throw new InvalidOperationException(
                "Integration tests must use user05_test and user05.");
        }
    }

    public IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AuctionDatabase"] = ConnectionString
            })
            .Build();
    }

    public async Task ResetAsync()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var bidsCommand = new MySqlCommand("DELETE FROM bids;", connection);
        await bidsCommand.ExecuteNonQueryAsync();

        await using var auctionsCommand = new MySqlCommand("DELETE FROM auctions;", connection);
        await auctionsCommand.ExecuteNonQueryAsync();

        await using var usersCommand = new MySqlCommand("DELETE FROM users;", connection);
        await usersCommand.ExecuteNonQueryAsync();
    }
}
