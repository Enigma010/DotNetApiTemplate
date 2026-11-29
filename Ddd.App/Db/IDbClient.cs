using Ddd.App.UnitOfWork;
using System.Linq.Expressions;

namespace Ddd.App.Db
{
    /// <summary>
    /// Interface to a database, supports CRUD operations, used so that different database can be
    /// substituted without impacting the repository service
    /// </summary>
    public interface IDbClient : IUnitOfWork
    {
        public const string UserNamePattern = "{username}";
        public const string PasswordPattern = "{password}";
        public const string PortPattern = "{port}";
        public const string DatabaseNamePattern = "{database}";
        /// <summary>
        /// Inserts the entity into the database
        /// </summary>
        /// <typeparam name="DbType">The database type</typeparam>
        /// <typeparam name="IdType">The database ID type</typeparam>
        /// <param name="entity">The entity</param>
        /// <returns>The awaitable task</returns>
        Task InsertAsync<DbType, IdType>(DbType entity) where DbType : IDbEntity<IdType>;
        /// <summary>
        /// Deletes the entity from the database
        /// </summary>
        /// <typeparam name="DbType">The database type</typeparam>
        /// <typeparam name="IdType">The database ID type</typeparam>
        /// <param name="entity">The entity</param>
        /// <returns>The awaitable task</returns>
        Task DeleteAsync<DbType, IdType>(DbType entity) where DbType : IDbEntity<IdType>;
        /// <summary>
        /// Update the entity in the database
        /// </summary>
        /// <typeparam name="DbType">The database type</typeparam>
        /// <typeparam name="IdType">The database ID type</typeparam>
        /// <param name="entity">The entity</param>
        /// <returns>The awaitable task</returns>
        Task UpdateAsync<DbType, IdType>(DbType entity) where DbType : IDbEntity<IdType> where IdType : IComparable;
        /// <summary>
        /// Gets the entity from the database
        /// </summary>
        /// <typeparam name="DbType">The database type</typeparam>
        /// <typeparam name="IdType">The database ID type</typeparam>
        /// <param name="id">The ID of the entity to retrieve</param>
        /// <returns>The awaitable task</returns>
        Task<DbType> GetAsync<DbType, IdType>(IdType id);
        /// <summary>
        /// Gets entities from the database
        /// </summary>
        /// <typeparam name="DbType">The database type</typeparam>
        /// <typeparam name="IdType">The database ID type</typeparam>
        /// <param name="paging">The paging information (definitions of what and how many entities to read)</param>
        /// <param name="sort">The sorting expression</param>
        /// <returns>The awaitable task</returns>
        Task<IEnumerable<DbType>> GetAsync<DbType, IdType>(Paging paging, Expression<Func<DbType, object>>? sort = null) where DbType : IDbEntity<IdType>;
        /// <summary>
        /// Gets entities from the database based on a filter
        /// </summary>
        /// <typeparam name="DbType">The database type</typeparam>
        /// <typeparam name="IdType">The database ID type</typeparam>
        /// <param name="expression">The filter expression</param>
        /// <param name="paging">The paging information</param>
        /// <param name="sort">The sorting expression</param>
        /// <returns>The awaitable task</returns>
        Task<IEnumerable<DbType>> GetAsync<DbType, IdType>(Expression<Func<DbType, bool>> expression, Paging paging, Expression<Func<DbType, object>>? sort = null) where DbType : IDbEntity<IdType>;
    }
}
