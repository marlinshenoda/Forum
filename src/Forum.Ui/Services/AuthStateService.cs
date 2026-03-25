namespace Forum.Ui.Services
{
    /// <summary>
    /// Manages the authenticated user state in the UI and stores the auth token
    /// </summary>
    public class AuthStateService(ITokenStore tokenStore)
    {
        public Guid? UserId { get; private set; }
        public string? UserName { get; private set; }
        public string? Email { get; private set; }
        public List<string> Roles { get; private set; } = [];
        public bool IsLoggedIn => UserId.HasValue;
        public bool IsAdmin => Roles.Contains("Admin");

        // Event triggered when authentication state changes
        event Action? OnChange;

        /// Sets the current user and saves the authentication token
        public void SetUser(Guid id, string userName, string email, List<string> roles, string token)
        {
        
            UserId = id;
            UserName = userName;
            Email = email;
            Roles = roles;
            tokenStore.SetToken(token);

            OnChange?.Invoke();
        }

        /// Clears the user state and removes the stored token
        public void Logout()
        {
            
            UserId = null;
            UserName = null;
            Email = null;
            Roles = [];

            
            tokenStore.SetToken(null);

            
            OnChange?.Invoke();
        }
    }
}
