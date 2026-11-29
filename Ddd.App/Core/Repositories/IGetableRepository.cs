namespace Ddd.App.Core.Repositories
{
    /// <summary>
    /// Represents a repository that you can retrieve entities from
    /// </summary>
    /// <typeparam name="EntityType">The entity type</typeparam>
    /// <typeparam name="EntityDtoType">The entity DTO type</typeparam>
    /// <typeparam name="IdType">The ID type</typeparam>
    public interface IGetableRepository<EntityType, EntityDtoType, IdType>
        where EntityDtoType : EntityDto<IdType>
        where EntityType : Entity<EntityDtoType, IdType>
        where IdType : IComparable
    {
        /// <summary>
        /// Gets the entity
        /// </summary>
        /// <param name="id">The ID of the entity</param>
        /// <returns>The entity</returns>
        Task<EntityType> GetAsync(IdType id);
    }
}
