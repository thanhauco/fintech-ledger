using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class AccountReadModel
{
    [BsonId]
    public Guid Id { get; set; }
    public string OwnerId { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; }
}