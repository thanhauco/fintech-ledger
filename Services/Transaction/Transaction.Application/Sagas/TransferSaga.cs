using MassTransit;

public class TransferSaga : ISaga, InitiatedBy<TransferStartedEvent>, Orchestrates<MoneyWithdrawnEvent>, Orchestrates<MoneyDepositedEvent>
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; }

    public async Task Consume(ConsumeContext<TransferStartedEvent> context)
    {
        // Start saga, send withdraw command
    }

    public async Task Consume(ConsumeContext<MoneyWithdrawnEvent> context)
    {
        // Send deposit command
    }

    public async Task Consume(ConsumeContext<MoneyDepositedEvent> context)
    {
        // Complete saga
    }
}