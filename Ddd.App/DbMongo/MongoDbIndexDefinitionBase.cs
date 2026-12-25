using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Ddd.App.DbMongo;

public abstract class MongoDbIndexDefinitionBase : MongoDbClient, IMongoDbIndexDefinition
{
    protected MongoDbIndexDefinitionBase(IConfiguration configuration, ILogger<MongoDbClient> logger) : base(configuration, logger)
    {
    }

    public abstract Task CreateIndexesAsync(CancellationToken ct);
}