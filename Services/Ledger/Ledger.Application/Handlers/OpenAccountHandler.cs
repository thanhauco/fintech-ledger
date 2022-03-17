using MediatR;
using Ledger.Domain.Aggregates;
using Ledger.Domain.ValueObjects;

public class OpenAccountHandler : IRequestHandler<OpenAccountCommand, Guid>
{
    private readonly IEventStore _eventStore;

    public OpenAccountHandler(IEventStore eventStore)
    {
        _eventStore = eventStore;
    }

    public async Task<Guid> Handle(OpenAccountCommand request, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var account = new Account(id, request.OwnerId, new Money(request.InitialAmount, request.Currency));
        await _eventStore.SaveAsync(account);
        return id;
    }
}