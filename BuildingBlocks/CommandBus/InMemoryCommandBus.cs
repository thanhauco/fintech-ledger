public class InMemoryCommandBus : ICommandBus
{
    private readonly IMediator _mediator;

    public InMemoryCommandBus(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task SendAsync<T>(T command) where T : class
    {
        await _mediator.Send(command);
    }
}