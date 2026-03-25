
namespace Forum.Ui.Services
{
    /// <summary>
    /// Stores the JWT access token and notifies when it changes
    /// </summary>
    public sealed class TokenStore : ITokenStore
    {
        // Current access token
        private string? _token;

       
        public string? AccessToken => _token;

        // Event triggered when the token changes
        public event Action? Changed;

        
        public void SetToken(string? token)
        {
            _token = token;
            Changed?.Invoke();
        }
    }
}
