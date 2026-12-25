using System.Diagnostics.CodeAnalysis;

using Ddd.App.Core;
using Ddd.App.Core.Services;
using Ddd.App.DbMongo;
using Ddd.App.DbMongo.Di;
using Ddd.App.Repositories;
using Ddd.App.Services;
using Ddd.App.UnitOfWork;

using DotNetApiEventBus.Di;

using DotNetApiLogging;
using DotNetApiLogging.Di;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Ddd.App.Di
{
    [ExcludeFromCodeCoverage]
    public static class DependencyInjector
    {
        /// <summary>
        /// Registers dependencies for the application
        /// </summary>
        /// <param name="builder">The application host builder</param>
        public static void AddAppDependencies(this IHostApplicationBuilder builder)
        {
            builder.Services.Configure<EnvConfig>(builder.Configuration.GetSection(EnvConfig.EnvConfigSectionName));
            builder.Services.Configure<AppConfig>(builder.Configuration.GetSection(AppConfig.ConfigurationSectionName));
            builder.Configuration.AddEnvironmentVariables();
            var serviceProvider = builder.Services.BuildServiceProvider();
            builder.AddMongoDbDependencies();
            LogConfig logConfig = builder.Configuration.GetSection(nameof(LogConfig)).Get<LogConfig>() ?? throw new InvalidOperationException($"Missing {nameof(LogConfig)} configuration");
            builder.AddEventBusDependencies(["Ddd.App"]);
            builder.AddLoggerDependencies(logConfig);
            builder.Services.AddScoped<IEventPublisherUnitOfWork, EventPublisherUnitOfWork>();
            builder.AddAppServices();
            builder.Services.AddHostedService<MongoDbIndexInitializer>();
            builder.AddAppRepositories();
            builder.AddAppRepositoryIndexDefinitions();
        }
        private static void AddAppServices(this IHostApplicationBuilder builder)
        {
            builder.Services.AddScoped<IConfigService, ConfigService>();
            builder.Services.AddScoped<IAppService, AppService>();
            builder.Services.AddScoped<IUsersService, UsersService>();
        }
        private static void AddAppRepositories(this IHostApplicationBuilder builder)
        {
            builder.Services.AddScoped<IConfigRepository, ConfigRepository>();
            builder.Services.AddScoped<IUsersRepository, UsersRepository>();
        }
        private static void AddAppRepositoryIndexDefinitions(this IHostApplicationBuilder builder)
        {
            builder.Services.AddScoped<IMongoDbIndexDefinition, UsersIndexDefinition>();
        }
    }
}