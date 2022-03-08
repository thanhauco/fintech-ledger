using Ledger.Domain.ValueObjects;
using BuildingBlocks.EventSourcing;

namespace Ledger.Domain.Aggregates;

public class Account : AggregateRoot
{
    public Money Balance { get; private set; }
    public string OwnerId { get; private set; }
    public bool IsActive { get; private set; }

    public Account() { }

    public Account(Guid id, string ownerId, Money initialDeposit)
    {
        ApplyChange(new AccountOpenedEvent(id, ownerId, initialDeposit));
    }

    public void Deposit(Money amount)
    {
        if (amount.Amount <= 0) throw new ArgumentException("Amount must be positive");
        ApplyChange(new MoneyDepositedEvent(Id, amount));
    }

    public void Withdraw(Money amount)
    {
        if (Balance.Amount < amount.Amount) throw new InvalidOperationException("Insufficient funds");
        ApplyChange(new MoneyWithdrawnEvent(Id, amount));
    }

    private void Apply(AccountOpenedEvent @event)
    {
        Id = @event.AggregateId;
        OwnerId = @event.OwnerId;
        Balance = @event.InitialDeposit;
        IsActive = true;
    }

    private void Apply(MoneyDepositedEvent @event)
    {
        Balance = Balance with { Amount = Balance.Amount + @event.Amount.Amount };
    }

    private void Apply(MoneyWithdrawnEvent @event)
    {
        Balance = Balance with { Amount = Balance.Amount - @event.Amount.Amount };
    }
}