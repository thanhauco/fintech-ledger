public class AmountRule : IFraudRule
{
    public bool IsFraudulent(Transaction tx)
    {
        return tx.Amount > 10000;
    }
}