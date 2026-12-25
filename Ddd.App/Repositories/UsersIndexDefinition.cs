using Ddd.App.DbMongo;
using Ddd.App.Entities;
using Ddd.App.Repositories.Dtos;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using MongoDB.Driver;

namespace Ddd.App.Repositories;

public class UsersIndexDefinition : MongoDbClient, IMongoDbIndexDefinition
{
    public UsersIndexDefinition(IConfiguration configuration, ILogger<MongoDbClient> logger)
        : base(configuration, logger)
    {
    }

    public async Task CreateIndexesAsync(CancellationToken ct)
    {
        var collection = GetCollection<UserDto>();
        List<CreateIndexModel<UserDto>> models = new List<CreateIndexModel<UserDto>>();
        models.Add(new CreateIndexModel<UserDto>(
            Builders<UserDto>.IndexKeys.Ascending(u => u.Email),
            new CreateIndexOptions { Unique = true }
        ));
        models.Add(new CreateIndexModel<UserDto>(
            Builders<UserDto>.IndexKeys.Ascending(u => u.UserName),
            new CreateIndexOptions { Unique = true }
        ));
        await collection.Indexes.CreateManyAsync(models, cancellationToken: ct);
    }
}