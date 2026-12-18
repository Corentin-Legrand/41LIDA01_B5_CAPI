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
    /// <returns>The chosen path.</returns>
    /// <exception cref="OperationCanceledException">Thrown when the user closes the dialog without choosing a file.</exception>
    public static string AskPathToSave(string title, string defaultFileName)
    {
        SaveFileDialog dialog = new()
        {
            Title = title,
            FileName = defaultFileName,
            Filter = JsonFilter,
            DefaultExt = JsonExtension
        };

        return GetChosenPath(dialog);
    }

    /// <summary>
    /// Asks the user which JSON file to read.
    /// </summary>
    /// <param name="title">The title of the dialog.</param>
    /// <returns>The chosen path.</returns>
    /// <exception cref="OperationCanceledException">Thrown when the user closes the dialog without choosing a file.</exception>
    public static string AskPathToOpen(string title)
    {
        OpenFileDialog dialog = new()
        {
            Title = title,
            Filter = JsonFilter
        };

        return GetChosenPath(dialog);
    }

    private static string GetChosenPath(FileDialog dialog)
    {
        if (dialog.ShowDialog() != true)
        {
            throw new OperationCanceledException("The user closed the dialog without choosing a file.");
        }

        return dialog.FileName;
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
