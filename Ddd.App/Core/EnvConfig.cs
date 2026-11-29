namespace Ddd.App.Core
{
    /// <summary>
    /// The environment configuration
    /// </summary>
    public class EnvConfig
    {
        public const string EnvConfigSectionName = nameof(EnvConfig);
        /// <summary>
        /// The path where the environment configuration can be found
        /// </summary>
        public string Path { get; set; }  = string.Empty;
    }
}
