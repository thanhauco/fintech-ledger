public class FeedService : BackgroundService
{
    private readonly IHubContext<MarketHub> _hub;

    public FeedService(IHubContext<MarketHub> hub)
    {
        _hub = hub;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await _hub.Clients.All.SendAsync("Update", GenerateData());
            await Task.Delay(1000);
        }
    }
}