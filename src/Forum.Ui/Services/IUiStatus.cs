

namespace Forum.Ui.Services
{
    /// <summary>
    /// Tracks UI interface loading state and error messages and notifies when the state changes
    /// </summary>
    public record UiError(string Title, string Detail);
    public interface IUiStatus
    {bool IsBusy { get; }

     UiError? Error { get; }
     
     event Action? Changed;
     void Busy(bool on);
     void SetError(UiError? error);
     void ClearError();
    }
}
