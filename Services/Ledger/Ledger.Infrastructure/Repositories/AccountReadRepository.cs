public AccountReadRepository(IMongoDatabase database, IConfiguration config)
{
    var readReplicaUrl = config["ReadReplica"];
    var client = new MongoClient(readReplicaUrl);
    _collection = client.GetDatabase("ledger").GetCollection<AccountReadModel>("accounts");
}