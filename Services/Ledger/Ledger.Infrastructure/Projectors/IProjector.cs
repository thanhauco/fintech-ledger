using BuildingBlocks.EventSourcing;

public interface IProjector
{
    Task Project(IDomainEvent @event);
}