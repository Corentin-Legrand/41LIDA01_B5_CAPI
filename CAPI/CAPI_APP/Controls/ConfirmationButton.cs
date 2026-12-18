using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CAPI_APP.Controls;

/// <summary>
/// A button that asks the user to confirm before executing its command.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public class ConfirmationButton : Button
{
    private string confirmationMessage = string.Empty;

    /// <summary>
    /// Gets or sets the question displayed in the confirmation dialog.
    /// </summary>
    public string ConfirmationMessage
    {
        get { return confirmationMessage; }
        set { confirmationMessage = value; }
    }

    /// <summary>
    /// Asks the user to confirm, then executes the command the button carried when it was clicked.
    /// The command is read before the dialog opens because the button may leave the screen while the dialog
    /// is open (for instance when the discussion timer starts the next round), its binding then giving no command.
    /// </summary>
    protected override void OnClick()
    {
        ICommand? command = Command;
        object? parameter = CommandParameter;

        MessageBoxResult answer = MessageBox.Show(confirmationMessage, "Confirmation",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (answer == MessageBoxResult.Yes && command is not null && command.CanExecute(parameter))
        {
            command.Execute(parameter);
        }
    }
}
