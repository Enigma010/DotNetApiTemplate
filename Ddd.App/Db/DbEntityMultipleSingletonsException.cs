namespace Ddd.App.Db
{
    /// <summary>
    /// Exception thrown when a singleton repository has multiple entities in it
    /// </summary>
    /// <typeparam name="EntityType"></typeparam>
    public class DbEntityMultipleSingletonsException<EntityType> : Exception
    {
        /// <summary>
        /// Creates a new exception
        /// </summary>
        /// <param name="existingEntity">The entity that already exists in the singleton repository</param>
        public DbEntityMultipleSingletonsException(EntityType existingEntity) : base()
        {
            ExistingEntity = existingEntity;
        }
        /// <summary>
        /// The entity that already exists in the singleton repository<
        /// </summary>
        public EntityType ExistingEntity
        {
            get;
            private set;
        }
    }
}
