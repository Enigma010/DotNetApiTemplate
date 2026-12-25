using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Ddd.App.DbMongo;

public class MongoDbIndexInitializer : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    public MongoDbIndexInitializer(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public IEnumerable<IMongoDbIndexDefinition> IndexDefinitions { get; }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        scope.ServiceProvider.GetServices<IMongoDbIndexDefinition>().ToList().ForEach(async indexDefinition =>
        {
            await indexDefinition.CreateIndexesAsync(cancellationToken);
        });
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}