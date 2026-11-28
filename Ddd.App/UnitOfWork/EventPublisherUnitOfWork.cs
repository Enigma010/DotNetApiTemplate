using DotNetApiEventBus;
using System.Diagnostics.CodeAnalysis;

namespace Ddd.App.UnitOfWork
{
    /// <summary>
    /// Publishes events to the event bus
    /// </summary>
    [ExcludeFromCodeCoverage(Justification = "This class is a simple implementation of the IEventPublisherUnitOfWork interface and does not contain any complex logic that requires unit testing.")]
    public class EventPublisherUnitOfWork : IEventPublisherUnitOfWork
    {
        private readonly IEventPublisher _eventPublisher;
        /// <summary>
        /// Creates a new event publisher
        /// </summary>
        /// <param name="eventPublisher"></param>
        public EventPublisherUnitOfWork(IEventPublisher eventPublisher)
        {
            _eventPublisher = eventPublisher;
        }
        /// <summary>
        /// Whether this publisher uses transaction scopes or not
        /// </summary>
        public bool UseScopedTransactions => false;
        /// <summary>
        /// Begin the transation
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">Thrown if the event publisher is invalie</exception>

        public async Task Begin()
        {
            EventPublisher eventPublish = _eventPublisher as EventPublisher
                ?? throw new InvalidOperationException("Event publisher is not of correct type");
            await eventPublish.Begin();
        }
        /// <summary>
        /// Commits the transaction
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">Thrown if the event publisher is invalie</exception>
        public async Task Commit()
        {
            EventPublisher eventPublish = _eventPublisher as EventPublisher
                ?? throw new InvalidOperationException("Event publisher is not of correct type");
            await eventPublish.Commit();
        }

        /// <summary>
        /// Publishes the events to the event bus
        /// </summary>
        /// <param name="events">The events</param>
        /// <returns></returns>
        public async Task Publish(IEnumerable<object> events)
        {
            await _eventPublisher.Publish(events);
        }

        /// <summary>
        /// Rollback the transaction
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">Thrown if the event publisher is invalie</exception>
        public async Task Rollback()
        {
            EventPublisher eventPublish = _eventPublisher as EventPublisher
                ?? throw new InvalidOperationException("Event publisher is not of correct type");
            await eventPublish.Rollback();
        }
    }
}
