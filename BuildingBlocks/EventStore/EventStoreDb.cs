public class EventStoreDb : IEventStore
{
    public async Task Optimize()
    {
        // Scavenge database to reclaim space
        await _client.ScavengeAsync();
    }
}