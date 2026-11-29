namespace Ddd.App.Db
{
    /// <summary>
    /// Entity interface, allows database to be able to find the ID
    /// of the entity
    /// </summary>
    /// <typeparam name="IdType">The type of ID used to identify the entity</typeparam>
    public interface IDbEntity<IdType>
    {
        /// <summary>
        /// The ID of the entity
        /// </summary>
        public IdType Id { get; }
    }
}
