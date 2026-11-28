using Ddd.App.Core;

namespace Ddd.App.Repositories.Dtos
{
    public class ConfigDto : EntityDto<Guid>
    {
        /// <summary>
        /// Creates a new configuration
        /// </summary>
        /// <param name="idFunc">The function to generate a new ID</param>
        public ConfigDto(Func<Guid> idFunc) : base(idFunc)
        {
        }
        /// <summary>
        /// The name of the configuration
        /// </summary>
        public string Name { get; internal set; } = string.Empty;
    }
}
