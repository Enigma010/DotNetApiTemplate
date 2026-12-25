using System.Diagnostics.CodeAnalysis;

using Ddd.App.Events.Config;

using DotNetApiEventBus;

using DotNetApiLogging;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Ddd.App.EventSubscribers
{
    /// <summary>
    /// The create config consumer example, this functionally doesn't do anything and is just used to show how to 
    /// consume messages from the message bus.  Note that I'm not sure if this should really run in the App that's
    /// running in the API probject or if it should be in another project
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class CreateConfigEventSubscriber : EventSubscriber<ConfigCreatedEvent>
    {
        /// <summary>
        /// Creates a new consumer
        /// </summary>
        /// <param name="logger"></param>
        public CreateConfigEventSubscriber(ILogger<EventSubscriber<ConfigCreatedEvent>> logger, IConfiguration configuration) : base(logger, configuration)
        {
        }
        /// <summary>
        /// Consumes the create configuration event and responds to it, in this case just logging
        /// it to the screen
        /// </summary>
        /// <param name="event">The create configuration event</param>
        /// <returns></returns>
        public override async Task Respond(ConfigCreatedEvent @event)
        {
            _logger.LogInformationCaller("Received {@EventName} Id: {@Id} Name: {@Name}", args: [nameof(ConfigRenamedEvent), @event.Id, @event.Name]);
            await Task.CompletedTask;
        }
    }
}