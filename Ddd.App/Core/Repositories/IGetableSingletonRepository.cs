namespace Ddd.App.Core.Repositories
{
    /// Represents a singletonrepository that you can retrieve the entity from
    /// </summary>
    /// <typeparam name="EntityType">The entity type</typeparam>
    /// <typeparam name="EntityDtoType">The entity DTO type</typeparam>
    /// <typeparam name="IdType">The ID type</typeparam>
    public interface IGetableSingletonRepository<EntityType, EntityDtoType, IdType>
        where EntityDtoType : EntityDto<IdType>
        where EntityType : Entity<EntityDtoType, IdType>
        where IdType : IComparable
    {
        /// <summary>
        /// Gets the entity
        /// </summary>
        /// <returns>The entity</returns>
        Task<EntityType> GetAsync();
    }
}
