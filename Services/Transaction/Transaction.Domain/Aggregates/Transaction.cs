namespace Transaction.Domain.Aggregates;

public class Transaction
{
    public Guid Id { get; set; }
    public string SourceAccountId { get; set; }
    public string DestinationAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
}