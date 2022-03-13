using BuildingBlocks.EventSourcing;

public interface IEventStore
{
    Task SaveAsync(AggregateRoot aggregate);
    Task<T> LoadAsync<T>(Guid aggregateId) where T : AggregateRoot, new();
}