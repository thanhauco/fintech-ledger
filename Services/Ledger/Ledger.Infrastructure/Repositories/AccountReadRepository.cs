using MongoDB.Driver;

public class AccountReadRepository : IAccountReadRepository
{
    private readonly IMongoCollection<AccountReadModel> _collection;

    public AccountReadRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<AccountReadModel>("accounts");
    }

    public async Task<AccountReadModel> GetByIdAsync(Guid id)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }
}