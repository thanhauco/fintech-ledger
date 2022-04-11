using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class LedgerControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public LedgerControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Open_account_returns_created()
    {
        var client = _factory.CreateClient();
        // Test logic
    }
}