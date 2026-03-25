using System.Net.Http.Headers;

namespace Forum.Ui.Services
{
    /// <summary>
    /// HTTP message handler that attaches the JWT Bearer token 
    /// from TokenStore to every outgoing API request.
    /// </summary>
    public sealed class JwtMessageHandler(ITokenStore tokens) : DelegatingHandler
    {
        /// <summary>
        /// Intercepts outgoing HTTP requests before they are sent.
        /// </summary>
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Get stored access token
            var token = tokens.AccessToken;

            // If token exists, attach it as Authorization header
            if (!string.IsNullOrWhiteSpace(token))
            {
               
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // Continue request pipeline
            return base.SendAsync(request, cancellationToken);
        }
    }
}
