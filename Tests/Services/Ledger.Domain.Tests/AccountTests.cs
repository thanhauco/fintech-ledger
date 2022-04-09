using Xunit;
using Ledger.Domain.Aggregates;
using Ledger.Domain.ValueObjects;

public class AccountTests
{
    [Fact]
    public void Opening_account_sets_initial_balance()
    {
        var account = new Account(Guid.NewGuid(), "user1", new Money(100, "USD"));
        Assert.Equal(100, account.Balance.Amount);
    }
}