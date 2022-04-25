public class RuleEngine
{
    private readonly IEnumerable<IFraudRule> _rules;

    public RuleEngine(IEnumerable<IFraudRule> rules)
    {
        _rules = rules;
    }

    public bool CheckFraud(Transaction tx)
    {
        return _rules.Any(r => r.IsFraudulent(tx));
    }
}