using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace SimpleAuctions.IntegrationTests.Infrastructure;

public class SimpleAuctionsFactory : WebApplicationFactory<Program>
{
    private readonly TestDatabase _database;

    public SimpleAuctionsFactory(TestDatabase database)
    {
        _database = database;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AuctionDatabase"] = _database.ConnectionString
            });
        });
    }
}