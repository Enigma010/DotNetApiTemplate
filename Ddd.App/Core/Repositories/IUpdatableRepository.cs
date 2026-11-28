namespace Ddd.App.Core.Repositories
{
    /// <summary>
    /// Represents a repository that you can update an entity
    /// </summary>
    /// <typeparam name="EntityType">The entity type</typeparam>
    /// <typeparam name="EntityDtoType">The entity DTO type</typeparam>
    /// <typeparam name="IdType">The ID type</typeparam>
    public interface IUpdatableRepository<EntityType, EntityDtoType, IdType>
        where EntityDtoType : EntityDto<IdType>
        where EntityType : Entity<EntityDtoType, IdType>
        where IdType : IComparable
    {
        /// <summary>
        /// Updates the entity
        /// </summary>
        /// <param name="entity">The entity</param>
        /// <returns>The entity</returns>
        Task<EntityType> UpdateAsync(EntityType entity);
    }
}
