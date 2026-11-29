namespace Ddd.App.Entities
{
    /// <summary>
    /// Extension methods for working with variables
    /// </summary>
    public static class VariableExtensions
    {
        /// <summary>
        /// Substitute the variables values into the template string based on the variable names
        /// </summary>
        /// <param name="variables">The variables</param>
        /// <param name="template">The template string with the variable names in it</param>
        /// <returns>The string with the replace variable values in it</returns>
        public static string? Substitute(this IEnumerable<Variable> variables, string? template)
        {
            if (string.IsNullOrEmpty(template))
            {
                return template;
            }
            foreach (var variable in variables)
            {
                template = variable.Substitute(template);
            }
            return template;
        }
        /// <summary>
        /// Substitute variable value into the template string based on the variable name
        /// </summary>
        /// <param name="variable">The variable</param>
        /// <param name="template">The template string with the variable name in it </param>
        /// <returns>The string with the replace variable value in it</returns>
        public static string? Substitute(this Variable variable, string? template)
        {
            if (string.IsNullOrEmpty(template))
            {
                return template;
            }
            return template.Replace($"${{{variable.Name}}}", variable.Value ?? string.Empty);
        }
    }
}
