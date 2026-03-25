namespace Forum.Infrastructure.Auth
{
    /// <summary>
    /// Configuration options used for generating and validating JWT tokens.
    /// These values are typically loaded from application settings and define
    /// the issuer, audience, signing key, and token expiration time.
    /// </summary>
    public class JwtOptions
    {

        public string Issuer { get; set; } = "";


        public string Audience { get; set; } = "";


        public string Key { get; set; } = "";

      
        public int ExpiresInMinutes { get; set; } = 1;
    }
}
