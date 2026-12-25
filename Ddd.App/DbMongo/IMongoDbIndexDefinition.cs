using MongoDB.Driver;

namespace Ddd.App.DbMongo;

public interface IMongoDbIndexDefinition
{
    Task CreateIndexesAsync(CancellationToken ct);
}