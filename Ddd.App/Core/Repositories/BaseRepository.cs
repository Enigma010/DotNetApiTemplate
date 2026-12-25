using System.Linq.Expressions;

using Ddd.App.Db;
using Ddd.App.UnitOfWork;

using DotNetApiLogging;

using Microsoft.Extensions.Logging;

namespace Ddd.App.Core.Repositories
{
    /// <summary>
    /// Base repository interface
    /// </summary>
    /// <typeparam name="EntityType">The entity type</typeparam>
    /// <typeparam name="IdType">The ID type of that entity</typeparam>
    public interface IBaseRepository<EntityType, EntityDtoType, IdType> :
        IGetableRepository<EntityType, EntityDtoType, IdType>,
        IUpdatableRepository<EntityType, EntityDtoType, IdType>,
        IUnitOfWork

        where EntityDtoType : EntityDto<IdType>
        where EntityType : Entity<EntityDtoType, IdType>
        where IdType : IComparable
    {
        Task<IEnumerable<EntityType>> GetAsync(Paging paging);
        Task<IEnumerable<EntityType>> GetAsync(Expression<Func<EntityDtoType, bool>> expression, Paging paging);
        Task<EntityType> InsertAsync(EntityType entity);
        Task DeleteAsync(EntityType entity);
    }
    /// <summary>
    /// Base repository object, the repository object interfaces with a data storage
    /// service, like a database.  This base repository supports standarnd operations like get entity,
    /// get all entities, create entity, update endity, delete entity.  Typically all you need to
    /// do is extend this class and that's all you need to do to support standard CRUD operations
    /// </summary>
    /// <typeparam name="RepositoryType">The type of repository</typeparam>
    /// <typeparam name="EntityType">The type of eneity</typeparam>
    /// <typeparam name="IdType">The type of ID</typeparam>
    public class BaseRepository<RepositoryType, EntityType, EntityDtoType, IdType>
        : IBaseRepository<EntityType, EntityDtoType, IdType>
        where EntityDtoType : EntityDto<IdType>
        where EntityType : Entity<EntityDtoType, IdType>
        where IdType : IComparable
    {
        protected readonly ILogger<RepositoryType> _logger;
        protected readonly IDbClient _dbClient;

        public bool UseScopedTransactions => false;

        /// <summary>
        /// Creates a new base repository
        /// </summary>
        /// <param name="dbClient">The database dbClient</param>
        /// <param name="logger">The logger</param>
        public BaseRepository(IDbClient dbClient,
            ILogger<RepositoryType> logger)
        {
            _dbClient = dbClient;
            _logger = logger;
        }
        /// <summary>
        /// Insert or createa a new entity
        /// </summary>
        /// <param name="entity">The entity</param>
        /// <returns>The entity created</returns>
        public virtual async Task<EntityType> InsertAsync(EntityType entity)
        {
            _logger.LogInformationCaller("InsertAsync {@entity}", args: [entity]);
            _logger.LogInformation("Inserting {Id}", entity.Id);
            await _dbClient.InsertAsync<EntityDtoType, IdType>(entity.GetDto());
            _logger.LogInformation("Inserted {Id}", entity.Id);
            return entity;
        }

        /// <summary>
        /// Updates an entity
        /// </summary>
        /// <param name="entity">The entity to update</param>
        /// <returns>The entity updated</returns>
        public virtual async Task<EntityType> UpdateAsync(EntityType entity)
        {
            _logger.LogInformationCaller("UpdateAsync {@entity}", args: [entity]);
            _logger.LogInformation("Updating {Id}", entity.Id);
            await _dbClient.UpdateAsync<EntityDtoType, IdType>(entity.GetDto());
            _logger.LogInformation("Updated {Id}", entity.Id);
            return entity;
        }

        /// <summary>
        /// Deletes an entity
        /// </summary>
        /// <param name="id">The ID of the entity</param>
        /// <returns></returns>
        public virtual async Task DeleteAsync(EntityType entity)
        {
            _logger.LogInformationCaller("DeleteAsync {@entity}", args: [entity]);
            _logger.LogInformation("Marking entity {Id} as deleted", entity.Id);
            entity.Deleted();
            _logger.LogInformation("Marked entity {Id} as deleted", entity.Id);
            _logger.LogInformation("Deleting {Id}", entity.Id);
            await _dbClient.DeleteAsync<EntityDtoType, IdType>(entity.GetDto());
            _logger.LogInformation("Deleted {Id}", entity.Id);
        }

        /// <summary>
        /// Gets an entity identified by the ID
        /// </summary>
        /// <param name="id">The ID of the entity</param>
        /// <returns>The entity</returns>
        public virtual async Task<EntityType> GetAsync(IdType id)
        {
            _logger.LogInformationCaller("GetAsync {@id}", args: [id]);
            _logger.LogInformation("Getting {Id}", id);
            EntityDtoType entityDto = await _dbClient.GetAsync<EntityDtoType, IdType>(id);
            EntityType entity = (EntityType?)Activator.CreateInstance(typeof(EntityType), entityDto) ?? throw new NullReferenceException();
            _logger.LogInformation("Got {Id}", id);
            ClearEvents(new List<EntityType> { entity });
            return entity;
        }

        /// <summary>
        /// Gets entities based on an expression
        /// </summary>
        /// <typeparam name="EntityType">The entity type</typeparam>
        /// <param name="expression">The filter expression</param>
        /// <returns>The entities that match the expression</returns>
        public virtual async Task<IEnumerable<EntityType>> GetAsync(Expression<Func<EntityDtoType, bool>> expression, Paging paging)
        {
            _logger.LogInformationCaller("GetAsync expression: {@expression}, paging: {@paging}", args: [expression, paging]);
            _logger.LogInformation("Getting by expression");
            IEnumerable<EntityDtoType> entityDtos = await _dbClient.GetAsync<EntityDtoType, IdType>(expression, paging);
            _logger.LogInformation("Got by expression");
            IEnumerable<EntityType> entites = entityDtos.Select(GetEntity);
            ClearEvents(entites);
            return entites;
        }

        /// <summary>
        /// Gets all entities
        /// </summary>
        /// <returns>All of the entities</returns>
        public virtual async Task<IEnumerable<EntityType>> GetAsync(Paging paging)
        {
            _logger.LogInformationCaller("GetAsync paging: {@paging}", args: [paging]);
            _logger.LogInformation("Getting all");
            IEnumerable<EntityDtoType> entityDtos = await _dbClient.GetAsync<EntityDtoType, IdType>(paging);
            _logger.LogInformation("Got all");
            IEnumerable<EntityType> entities = entityDtos.Select(GetEntity);
            ClearEvents(entities);
            return entities;
        }

        /// <summary>
        /// Begins a unit of work
        /// </summary>
        /// <returns></returns>
        public async Task BeginAsync()
        {
            await _dbClient.BeginAsync();
        }

        /// <summary>
        /// Commits a unit of work
        /// </summary>
        /// <returns></returns>
        public async Task CommitAsymc()
        {
            await _dbClient.CommitAsymc();
        }
        /// <summary>
        /// Rollbacks a unit of work
        /// </summary>
        /// <returns></returns>
        public async Task RollbackAsync()
        {
            await _dbClient.RollbackAsync();
        }
        /// <summary>
        /// Gets an entity by an expression that we expect to only have zero to one matches for
        /// </summary>
        /// <param name="expression">The expression</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        protected async Task<EntityType?> GetExpectedSingleAsync(Expression<Func<EntityDtoType, bool>> expression)
        {
            var dtos = await _dbClient.GetAsync<EntityDtoType, IdType>(expression, new Paging());
            if (dtos == null || !dtos.Any())
            {
                return null;
            }
            if (dtos.Count() > 1)
            {
                throw new DbMultipleEntitiesException<EntityType>(dtos.Select(GetEntity));
            }
            return GetEntity(dtos.First());
        }
        /// <summary>
        /// Clears the events on the entities
        /// </summary>
        /// <param name="entities">The entities</param>
        private void ClearEvents(IEnumerable<EntityType> entities)
        {

            _logger.LogInformationCaller("ClearEvents: {@entities}", args: [entities]);
            _logger.LogInformation("Clearing events");
            entities.ToList().ForEach(entity => entity.ClearEvents());
        }

        /// <summary>
        /// Gets an entity object from an entity dto object
        /// </summary>
        /// <param name="entityDto">The entity dto</param>
        /// <returns>The entity</returns>
        /// <exception cref="NullReferenceException">Thrown if unable to get entity from the dto</exception>
        private EntityType GetEntity(EntityDtoType entityDto)
        {
            return (EntityType?)Activator.CreateInstance(typeof(EntityType), entityDto) ?? throw new NullReferenceException();
        }
    }
}