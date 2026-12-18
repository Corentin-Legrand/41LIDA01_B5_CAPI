using System.Windows;
using Microsoft.Win32;

namespace CAPI_APP.Services;

/// <summary>
/// Shows the dialogs used by the view models: choosing a JSON file to write or to read, and informing the user.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public static class DialogService
{
    private const string JsonFilter = "Fichier JSON (*.json)|*.json";
    private const string JsonExtension = ".json";

    /// <summary>
    /// Asks the user where to write a JSON file.
    /// </summary>
    /// <param name="title">The title of the dialog.</param>
    /// <param name="defaultFileName">The file name suggested to the user.</param>
    /// <param name="path">The chosen path, or an empty string when the user cancels.</param>
    /// <returns><see langword="true"/> when the user chose a path, <see langword="false"/> when they cancelled.</returns>
    public static bool AskPathToSave(string title, string defaultFileName, out string path)
    {
        SaveFileDialog dialog = new()
        {
            Title = title,
            FileName = defaultFileName,
            Filter = JsonFilter,
            DefaultExt = JsonExtension
        };

        bool isPathChosen = dialog.ShowDialog() == true;
        path = isPathChosen ? dialog.FileName : string.Empty;
        return isPathChosen;
    }

    /// <summary>
    /// Asks the user which JSON file to read.
    /// </summary>
    /// <param name="title">The title of the dialog.</param>
    /// <param name="path">The chosen path, or an empty string when the user cancels.</param>
    /// <returns><see langword="true"/> when the user chose a file, <see langword="false"/> when they cancelled.</returns>
    public static bool AskPathToOpen(string title, out string path)
    {
        OpenFileDialog dialog = new()
        {
            Title = title,
            Filter = JsonFilter
        };

        bool isPathChosen = dialog.ShowDialog() == true;
        path = isPathChosen ? dialog.FileName : string.Empty;
        return isPathChosen;
    }

    /// <summary>
    /// Shows an information message.
    /// </summary>
    /// <param name="message">The message to show.</param>
    public static void ShowInformation(string message)
    {
        MessageBox.Show(message, "Information", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>
    /// Shows an error message.
    /// </summary>
    /// <param name="message">The message to show.</param>
    public static void ShowError(string message)
    {
        MessageBox.Show(message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
