namespace Ddd.App.Entities
{
    /// <summary>
    /// A variable is a name value that can be used in different parts of the system
    /// </summary>
    public class Variable
    {
        /// <summary>
        /// The name of the variable
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// The value of the variable
        /// </summary>
        public string? Value { get; set; } = null;
    }
}
