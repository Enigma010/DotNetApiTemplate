using Ddd.App.Db;

namespace Ddd.App.Core
{
    /// <summary>
    /// Entity interface, allows database to be able to find the ID
    /// of the entity
    /// </summary>
    /// <typeparam name="IdType">The type of ID used to identify the entity</typeparam>
    public interface IEntity<EntityDtoType, IdType> : IDbEntity<IdType>
        where EntityDtoType : EntityDto<IdType>
    {
        /// <summary>
        /// Mark the entity as deleted. Entities get deleted in case events need to be transmitted
        /// when the entity is deleted
        /// </summary>
        public void Deleted();
        /// <summary>
        /// Add an event into the entities store
        /// </summary>
        /// <param name="addEvent">The event to be added</param>
        public void AddEvent(object addEvent);
        /// <summary>
        /// Gets the list of events
        /// </summary>
        /// <returns></returns>
        public IReadOnlyCollection<object> GetEvents();
        /// <summary>
        /// Removed all events from the entity
        /// </summary>
        public void ClearEvents();
        /// <summary>
        /// Gets the DTO object
        /// </summary>
        /// <returns></returns>
        public EntityDtoType GetDto();
    }
}
