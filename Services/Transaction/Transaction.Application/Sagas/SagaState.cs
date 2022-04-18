using MassTransit;

public class SagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; }
    public Guid TransactionId { get; set; }
}