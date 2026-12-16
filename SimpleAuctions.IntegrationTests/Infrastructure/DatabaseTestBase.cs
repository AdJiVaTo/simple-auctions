namespace SimpleAuctions.IntegrationTests.Infrastructure;

public abstract class DatabaseTestBase : IAsyncLifetime
{
    protected TestDatabase Database { get; } = new();

    public Task InitializeAsync() => Database.ResetAsync();

    public Task DisposeAsync() => Database.ResetAsync();
}