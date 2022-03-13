using EventStore.Client;
using BuildingBlocks.EventSourcing;
using System.Text.Json;

public class EventStoreDb : IEventStore
{
    private readonly EventStoreClient _client;

    public EventStoreDb(EventStoreClient client)
    {
        _client = client;
    }

    public async Task SaveAsync(AggregateRoot aggregate)
    {
        var events = aggregate.GetUncommittedChanges()
            .Select(e => new EventData(
                Uuid.NewUuid(),
                e.GetType().Name,
                JsonSerializer.SerializeToUtf8Bytes(e)
            ));

        await _client.AppendToStreamAsync(
            $"account-{aggregate.Id}",
            StreamState.Any,
            events
        );
    }

    public async Task<T> LoadAsync<T>(Guid aggregateId) where T : AggregateRoot, new()
    {
        // Implementation to read stream and rehydrate aggregate
        return new T();
    }
}