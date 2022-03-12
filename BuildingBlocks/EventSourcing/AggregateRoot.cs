namespace BuildingBlocks.EventSourcing;

public abstract class AggregateRoot
{
    public Guid Id { get; protected set; }
    private readonly List<IDomainEvent> _changes = new();
    public int Version { get; protected set; }

    public IEnumerable<IDomainEvent> GetUncommittedChanges() => _changes;

    public void MarkChangesAsCommitted()
    {
        _changes.Clear();
    }

    protected void ApplyChange(IDomainEvent @event)
    {
        ApplyChange(@event, true);
    }

    private void ApplyChange(IDomainEvent @event, bool isNew)
    {
        dynamic d = this;
        d.Apply((dynamic)@event);
        if (isNew) _changes.Add(@event);
    }
}