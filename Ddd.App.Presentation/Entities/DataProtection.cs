namespace Ddd.App.Presentation.Entities
{
    /// <summary>
    /// Data protection configuration
    /// </summary>
    public class DataProtection
    {
        public const string SectionName = nameof(DataProtection);
        /// <summary>
        /// The directory where data protection can be found
        /// </summary>
        public string Directory { get; set; } = string.Empty;
    }
}
