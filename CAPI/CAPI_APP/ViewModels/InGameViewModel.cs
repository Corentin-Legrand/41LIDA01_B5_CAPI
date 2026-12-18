using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CAPI_APP.ViewModels;

/// <summary>
/// Base of the screens shown while a game is running, from which the animator can go back to the setup screen.
/// </summary>
/// <remarks>
/// Author: A
/// </remarks>
public abstract partial class InGameViewModel : ObservableObject
{
    /// <summary>
    /// Occurs when the animator leaves the running game to go back to the setup screen.
    /// </summary>
    public event EventHandler? ReturnToSetupRequested;

    /// <summary>
    /// Leaves the running game and goes back to the setup screen.
    /// </summary>
    /// <remarks>
    /// Modified by: B (calls <see cref="RequestReturnToSetup"/>)
    /// </remarks>
    [RelayCommand]
    private void ReturnToSetup()
    {
        RequestReturnToSetup();
    }

    /// <summary>
    /// Asks to go back to the setup screen, for a screen that ends the game on its own, such as after a save.
    /// </summary>
    /// <remarks>
    /// Author: B
    /// </remarks>
    protected void RequestReturnToSetup()
    {
        ReturnToSetupRequested?.Invoke(this, EventArgs.Empty);
    }
}
