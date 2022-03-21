public class AccountProjector : IProjector
{
    private readonly IAccountReadRepository _repository;

    public async Task Project(IDomainEvent @event)
    {
        switch (@event)
        {
            case AccountOpenedEvent e:
                // Insert into MongoDB
                break;
            case MoneyDepositedEvent e:
                // Update balance in MongoDB
                break;
        }
    }
}