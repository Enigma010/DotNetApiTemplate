namespace Ddd.App.Presentation.Entities
{
    /// <summary>
    /// Web authentication configurations
    /// </summary>
    public class WebAuthentication
    {
        public const string SectionName = nameof(WebAuthentication);
        /// <summary>
        /// The authority
        /// </summary>
        public string Authority { get; set; } = string.Empty;
        /// <summary>
        /// The client ID
        /// </summary>
        public string ClientId { get; set; } = string.Empty;
        /// <summary>
        /// The cookie name
        /// </summary>
        public string CookieName { get; set; } = string.Empty;
        /// <summary>
        /// The logout URL
        /// </summary>
        public string LogoutUrl { get; set; } = string.Empty;
        /// <summary>
        /// The valild issuer
        /// </summary>
        public string ValidIssuer { get; set; } = string.Empty;
        /// <summary>
        /// The valid audience
        /// </summary>
        public string ValidAudience { get; set; } = string.Empty;
        /// <summary>
        /// Whether to require HTTPS or not
        /// </summary>
        public bool RequireHttpsMetadata { get; set; } = true;
        /// <summary>
        /// Whether to show PII or not
        /// </summary>
        public bool ShowPII { get; set; } = false;
    }
}
