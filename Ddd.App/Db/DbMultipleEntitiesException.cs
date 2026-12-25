namespace Ddd.App.Db
{
    /// <summary>
    /// Exception thrown when a singleton repository has multiple entities in it
    /// </summary>
    /// <typeparam name="EntityType"></typeparam>
    public class DbMultipleEntitiesException<EntityType> : Exception
    {
        /// <summary>
        /// Creates a new exception
        /// </summary>
        /// <param name="existingEntities">The entities that exist in the repository</param>
        public DbMultipleEntitiesException(IEnumerable<EntityType> existingEntities) : base()
        {
            ExistingEntities = existingEntities.ToList();
        }
        /// <summary>
        /// The entity that already exists in the repository<
        /// </summary>
        public List<EntityType> ExistingEntities
        {
            get;
            private set;
        }
    }
}