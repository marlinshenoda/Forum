
namespace Forum.Ui.Services
{
    /// <summary>
    /// Stores interface the JWT access token and notifies when it changes
    /// </summary>
    public interface ITokenStore
    {
      
        string? AccessToken { get; }

     
        void SetToken(string? token);

      
        event Action? Changed;
    }
}
