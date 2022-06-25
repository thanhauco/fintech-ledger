public class ShardManager
{
    private readonly Dictionary<string, string> _shardMap;

    public ShardManager(IConfiguration config)
    {
        _shardMap = config.GetSection("Sharding:Map").Get<Dictionary<string, string>>();
    }

    public string GetConnectionString(string key)
    {
        // Consistent hashing or range-based sharding logic
        return _shardMap["shard1"];
    }
}