using Ddd.App.Presentation.Entities;
using DotNetApiEventBusCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Ddd.App.Presentation.Services
{
    /// <summary>
    /// Web authentication service
    /// </summary>
    public class WebAuthenticationService
    {
        public const string AuthSecretKey = "AUTH_CLIENT_SECRET";

        private readonly IConfiguration _configuration;
        private readonly IOptions<WebAuthentication> _webAuthentication;
        public WebAuthenticationService(IConfiguration configuration,
            IOptions<WebAuthentication> webAuthentication)
        {
            _configuration = configuration;
            _webAuthentication = webAuthentication;
        }
        public enum Configs
        {
            [Config<string>(AuthSecretKey)]
            WebClientSecret
        }
        /// <summary>
        /// The web authentication configurations
        /// </summary>
        public WebAuthentication Authentication
        {
            get
            {
                return _webAuthentication.Value;
            }
        }
        /// <summary>
        /// Get the client secrets
        /// </summary>
        public string ClientSecret => GetClientSecret(_configuration);
        /// <summary>
        /// Gets the client secret
        /// </summary>
        /// <param name="configuration">The configuration</param>
        /// <returns>The client secret</returns>
        public static string GetClientSecret(IConfiguration configuration)
        {
            return Configs.WebClientSecret.GetRequiredValue<string>(configuration);
        }
    }
}
