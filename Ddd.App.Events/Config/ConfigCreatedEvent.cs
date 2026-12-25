namespace Ddd.App.Events.Config
{
    /// <summary>
    /// Config created event
    /// </summary>
    public class ConfigCreatedEvent
    {
        /// <summary>
        /// Config created event
        /// </summary>
        /// <param name="id">The ID of the configuration</param>
        /// <param name="name">The name of the configuration</param>
        public ConfigCreatedEvent(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
        /// <summary>
        /// The ID of the config
        /// </summary>
        public Guid Id { get; set; } = Guid.Empty;
        /// <summary>
        /// The name of the configuration
        /// </summary>
        public string Name
        {
            get;
            set;
        } = string.Empty;
    }
}
